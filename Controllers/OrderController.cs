using IKTOHA.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace IKTOHA.Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        
        public OrderController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Order List
        public async Task<IActionResult> Index()
        {
            // Admin sees all orders

            if (User.IsInRole("Admin"))
            {
                var allOrders = await _context.Orders
                    .OrderByDescending(x => x.OrderDate)
                    .ToListAsync();

                return View(allOrders);
            }

            // Customer sees only own orders

            var userId = _userManager.GetUserId(User);

            var customerOrders = await _context.Orders
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            return View(customerOrders);
        }

        // Order Details
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
                return NotFound();

            // Admin can see everything

            if (User.IsInRole("Admin"))
                return View(order);

            var userId = _userManager.GetUserId(User);

            if (order.UserId != userId)
                return Forbid();

            return View(order);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(
            int orderId,
            string status)
        {
            var order = await _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == orderId);

            if (order == null)
                return NotFound();

            // Restore stock only once
            if (status == "Cancelled" &&
                !order.StockRestored)
            {
                foreach (var item in order.OrderItems)
                {
                    var product = await _context.Products
                        .Include(p => p.SizeStocks)
                        .FirstOrDefaultAsync(
                            p => p.Id == item.ProductId);

                    if (product == null)
                        continue;

                    var stock = product.SizeStocks
                        .FirstOrDefault(
                            s => s.Size == item.Size);

                    if (stock != null)
                    {
                        stock.Stock += item.Quantity;
                    }
                }

                order.StockRestored = true;
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Order #{order.Id} updated to {status}.";

            return RedirectToAction(
                nameof(Details),
                new { id = order.Id });
        }
    }
}