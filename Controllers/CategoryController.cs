using IKTOHA.Web.Data;
using IKTOHA.Web.Models;
using IKTOHA.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IKTOHA.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CategoryController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // List Categories
        public IActionResult Index()
        {
            return View(_context.Categories.ToList());
        }

        // Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new CategoryViewModel());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Create(
    CategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? imagePath = null;

            if (model.ImageFile != null)
            {
                string uploadFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "categories");

                Directory.CreateDirectory(uploadFolder);

                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(
                        model.ImageFile.FileName);

                string filePath =
                    Path.Combine(uploadFolder, fileName);

                using var stream =
                    new FileStream(filePath, FileMode.Create);

                await model.ImageFile.CopyToAsync(stream);

                imagePath =
                    "/uploads/categories/" + fileName;
            }

            var category = new Category
            {
                Name = model.Name,
                ImageUrl = imagePath
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Edit
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var category =
                _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            var model = new CategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(
    CategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category =
                await _context.Categories.FindAsync(model.Id);

            if (category == null)
                return NotFound();

            category.Name = model.Name;

            if (model.ImageFile != null)
            {
                string uploadFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "categories");

                Directory.CreateDirectory(uploadFolder);

                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(
                        model.ImageFile.FileName);

                string filePath =
                    Path.Combine(uploadFolder, fileName);

                using var stream =
                    new FileStream(filePath, FileMode.Create);

                await model.ImageFile.CopyToAsync(stream);

                category.ImageUrl =
                    "/uploads/categories/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Delete
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            return View(category);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return RedirectToAction(nameof(Index));

            bool hasProducts = _context.Products
                .Any(x => x.CategoryId == id);

            if (hasProducts)
            {
                TempData["Error"] =
                    "Cannot delete category because products are assigned to it.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}