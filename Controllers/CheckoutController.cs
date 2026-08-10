using IKTOHA.Web.Data;
using IKTOHA.Web.Extensions;
using IKTOHA.Web.Models;
using IKTOHA.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace IKTOHA.Web.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public CheckoutController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(CheckoutViewModel model)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            if (!ModelState.IsValid)
                return View(model);

            // Final stock validation
            foreach (var item in cart)
            {
                var product = await _context.Products
                    .Include(p => p.SizeStocks)
                    .FirstOrDefaultAsync(p => p.Id == item.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError("", $"{item.ProductName} not found.");
                    return View(model);
                }

                var stock = product.SizeStocks
                    .FirstOrDefault(x => x.Size == item.Size);

                if (stock == null || stock.Stock < item.Quantity)
                {
                    ModelState.AddModelError("",
                        $"Insufficient stock for {item.ProductName} ({item.Size}).");

                    return View(model);
                }
            }

            string? userId = null;

            if (User.Identity != null &&
                User.Identity.IsAuthenticated)
            {
                userId = _userManager.GetUserId(User);
            }

            decimal subtotal =
    cart.Sum(x => x.Price * x.Quantity);

            decimal deliveryCharge = 0;

            if (subtotal < 1800)
            {
                deliveryCharge =
                    model.District == "Dhaka"
                        ? 60
                        : 120;
            }

            var order = new Order
            {
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                District = model.District,
                DeliveryCharge = deliveryCharge,
                OrderDate = DateTime.Now,
                Status = "Pending",
                UserId = userId,
                TotalAmount = subtotal + deliveryCharge
            };

            foreach (var item in cart)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Size = item.Size,
                    Price = item.Price,
                    Quantity = item.Quantity
                });

                var product = await _context.Products
                    .Include(p => p.SizeStocks)
                    .FirstAsync(p => p.Id == item.ProductId);

                var stock = product.SizeStocks
                    .First(x => x.Size == item.Size);

                // Deduct stock
                stock.Stock -= item.Quantity;
            }

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            // Clear cart
            HttpContext.Session.Remove("Cart");

            return RedirectToAction(nameof(Success),
                new { id = order.Id });
        }

        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}