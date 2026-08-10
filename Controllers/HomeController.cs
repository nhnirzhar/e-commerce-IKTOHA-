using IKTOHA.Web.Data;
using IKTOHA.Web.Models;
using IKTOHA.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IKTOHA.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _context.Banners
                .Where(x => x.IsActive)
                .ToListAsync();

            ViewBag.BannerCount = banners.Count;

            ViewBag.DatabaseName =
                _context.Database.GetDbConnection().Database;

            var model = new HomeViewModel
            {
                Banners = banners,

                Categories = await _context.Categories
                    .ToListAsync(),

                NewArrivals = await _context.Products
                    .Include(x => x.Images)
                    .Include(x => x.Category)
                    .OrderByDescending(x => x.Id)
                    .Take(8)
                    .ToListAsync(),

                FeaturedProducts = await _context.Products
                    .Include(x => x.Images)
                    .Include(x => x.Category)
                    .OrderByDescending(x => x.Id)
                    .Take(12)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}