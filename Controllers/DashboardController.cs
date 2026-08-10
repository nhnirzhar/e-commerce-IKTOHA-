using IKTOHA.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IKTOHA.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalOrders =
                await _context.Orders.CountAsync();

            ViewBag.TotalRevenue =
                await _context.Orders
                    .SumAsync(x => (decimal?)x.TotalAmount)
                    ?? 0;

            ViewBag.TotalProducts =
                await _context.Products.CountAsync();

            ViewBag.TotalCustomers =
                await _context.Users.CountAsync();

            ViewBag.RecentOrders =
                await _context.Orders
                    .OrderByDescending(x => x.OrderDate)
                    .Take(10)
                    .ToListAsync();

            ViewBag.LowStocks =
                await _context.ProductSizeStocks
                    .Include(x => x.Product)
                    .Where(x => x.Stock <= 5)
                    .ToListAsync();

            return View();
        }
    }
}