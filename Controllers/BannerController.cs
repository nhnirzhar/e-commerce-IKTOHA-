using IKTOHA.Web.Data;
using IKTOHA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IKTOHA.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BannerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public BannerController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Banners.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(x => x.Id == id);

            if (banner == null)
                return NotFound();

            return View(banner);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(x => x.Id == id);

            if (banner == null)
                return NotFound();

            return View(banner);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            Banner banner,
            IFormFile ImageFile)
        {
            if (ImageFile != null)
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "banners");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                banner.ImageUrl =
                    "/uploads/banners/" + fileName;
            }

            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
    Banner model,
    IFormFile? ImageFile)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (banner == null)
                return NotFound();

            banner.Title = model.Title;
            banner.Subtitle = model.Subtitle;
            banner.ButtonText = model.ButtonText;
            banner.ButtonLink = model.ButtonLink;
            banner.IsActive = model.IsActive;

            if (ImageFile != null)
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "banners");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                banner.ImageUrl =
                    "/uploads/banners/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(x => x.Id == id);

            if (banner != null)
            {
                _context.Banners.Remove(banner);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}