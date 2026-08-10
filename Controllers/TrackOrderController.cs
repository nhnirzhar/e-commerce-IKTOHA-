using IKTOHA.Web.Data;
using IKTOHA.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IKTOHA.Web.Controllers
{
    public class TrackOrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrackOrderController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // SEARCH PAGE
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(
            TrackOrderViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var orders = await _context.Orders
                .Where(x => x.Phone == model.Phone)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            ViewBag.Orders = orders;

            return View(model);
        }
    }
}