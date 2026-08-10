using IKTOHA.Web.Data;
using IKTOHA.Web.Models;
using IKTOHA.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace IKTOHA.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart =
                HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            return View(cart);
        }

        public IActionResult Remove(int productId, string size)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId &&
                x.Size == size);

            if (item != null)
            {
                cart.Remove(item);
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(
            int productId,
            string selectedSize,
            int quantity)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.SizeStocks)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
                return NotFound();

            // Validate size selected
            if (string.IsNullOrEmpty(selectedSize))
            {
                TempData["Error"] = "Please select a size.";

                return RedirectToAction(
                    "Details",
                    "Product",
                    new { id = productId });
            }

            // Validate stock
            var stock = product.SizeStocks
                .FirstOrDefault(x => x.Size == selectedSize);

            if (stock == null)
            {
                TempData["Error"] = "Selected size not available.";

                return RedirectToAction(
                    "Details",
                    "Product",
                    new { id = productId });
            }

            if (stock.Stock < quantity)
            {
                TempData["Error"] =
                    $"Only {stock.Stock} item(s) available for size {selectedSize}.";

                return RedirectToAction(
                    "Details",
                    "Product",
                    new { id = productId });
            }

            // Get cart from session
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            // Check if same product + same size already exists
            var existingItem = cart.FirstOrDefault(x =>
                x.ProductId == productId &&
                x.Size == selectedSize);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                string imageUrl = product.ImageUrl ?? "";

                if (product.Images != null &&
                    product.Images.Count > 0)
                {
                    imageUrl = product.Images.FirstOrDefault()?.ImageUrl ?? "";
                }

                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Size = selectedSize,
                    Quantity = quantity,
                    ImageUrl = imageUrl
                });
            }

            HttpContext.Session.SetObject("Cart", cart);

            TempData["Success"] = "Product added to cart.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(
            int productId,
            string size,
            int quantity)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId &&
                x.Size == size);

            if (item != null)
            {
                item.Quantity = quantity < 1 ? 1 : quantity;
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction(nameof(Index));
        }
    }
}