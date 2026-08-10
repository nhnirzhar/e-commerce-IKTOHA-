using IKTOHA.Web.Data;
using IKTOHA.Web.Models;
using IKTOHA.Web.Services;
using IKTOHA.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace IKTOHA.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _service;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductController(
            ProductService service,
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _service = service;
            _context = context;
            _environment = environment;
        }

        // =========================
        // PRODUCT LIST
        // =========================
        public async Task<IActionResult> Index(
    string searchTerm,
    int? categoryId)
        {
            var products = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.SizeStocks)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                products = products.Where(p =>
                    p.Name.Contains(searchTerm));
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p =>
                    p.CategoryId == categoryId);
            }

            ViewBag.Categories =
                await _context.Categories.ToListAsync();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.CategoryId = categoryId;

            return View(await products.ToListAsync());
        }

        // =========================
        // PRODUCT DETAILS
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var product = await _service.GetById(id);

            if (product == null)
                return NotFound();

            var relatedProducts = await _context.Products
                .Include(p => p.Images)
                .Where(p => p.CategoryId == product.CategoryId &&
                            p.Id != product.Id)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedProducts = relatedProducts;

            return View(product);
        }

        // =========================
        // CREATE (GET)
        // =========================
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories,
                "Id",
                "Name");

            return View();
        }

        // =========================
        // EDIT (GET)
        // =========================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.SizeStocks)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            var model = new ProductCreateViewModel
            {
                Id = product.Id,
                Name = product.Name,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                CategoryId = product.CategoryId,

                StockS = product.SizeStocks
                    .FirstOrDefault(x => x.Size == "S")?.Stock ?? 0,

                StockM = product.SizeStocks
                    .FirstOrDefault(x => x.Size == "M")?.Stock ?? 0,

                StockL = product.SizeStocks
                    .FirstOrDefault(x => x.Size == "L")?.Stock ?? 0,

                StockXL = product.SizeStocks
                    .FirstOrDefault(x => x.Size == "XL")?.Stock ?? 0
            };

            ViewBag.Categories = new SelectList(
                _context.Categories,
                "Id",
                "Name",
                product.CategoryId);

            ViewBag.ProductImages = product.Images;
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }



        // =========================
        // CREATE (POST)
        // =========================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    _context.Categories,
                    "Id",
                    "Name");

                return View(model);
            }

            // =========================
            // MAIN IMAGE UPLOAD (optional cover image)
            // =========================
            string? imagePath = null;

            if (model.ImageFile != null)
            {
                string uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "products");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(model.ImageFile.FileName);

                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                imagePath = "/uploads/products/" + fileName;
            }

            // =========================
            // CREATE PRODUCT
            // =========================
            var product = new Product
            {
                Name = model.Name,
                ShortDescription = model.ShortDescription,
                Description = model.Description,
                Price = model.Price,
                OldPrice = model.OldPrice,
                CategoryId = model.CategoryId,
                ImageUrl = imagePath
            };

            // =========================
            // SIZE STOCKS (CRITICAL)
            // =========================
            product.SizeStocks.Add(new ProductSizeStock
            {
                Size = "S",
                Stock = model.StockS
            });

            product.SizeStocks.Add(new ProductSizeStock
            {
                Size = "M",
                Stock = model.StockM
            });

            product.SizeStocks.Add(new ProductSizeStock
            {
                Size = "L",
                Stock = model.StockL
            });

            product.SizeStocks.Add(new ProductSizeStock
            {
                Size = "XL",
                Stock = model.StockXL
            });

            // =========================
            // MULTIPLE IMAGES UPLOAD
            // =========================
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                foreach (var file in model.ImageFiles)
                {
                    string uploadsFolder = Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "products");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string fileName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(file.FileName);

                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = "/uploads/products/" + fileName
                    });
                }
            }

            // =========================
            // SAVE TO DATABASE
            // =========================
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EDIT (POST)
        // =========================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    _context.Categories,
                    "Id",
                    "Name",
                    model.CategoryId);

                return View(model);
            }

            var product = await _context.Products
                .Include(p => p.SizeStocks)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == model.Id);

            if (product == null)
                return NotFound();

            product.Name = model.Name;
            product.ShortDescription = model.ShortDescription;
            product.Description = model.Description;
            product.Price = model.Price;
            product.OldPrice = model.OldPrice;
            product.CategoryId = model.CategoryId;

            UpdateSizeStock(product, "S", model.StockS);
            UpdateSizeStock(product, "M", model.StockM);
            UpdateSizeStock(product, "L", model.StockL);
            UpdateSizeStock(product, "XL", model.StockXL);

            // Replace product images if new images uploaded
            if (model.ImageFiles != null &&
                model.ImageFiles.Count > 0)
            {
                // Remove old image records
                if (model.ImageFiles != null &&
                    model.ImageFiles.Count > 0)
                {
                    foreach (var file in model.ImageFiles)
                    {
                        string uploadsFolder = Path.Combine(
                            _environment.WebRootPath,
                            "uploads",
                            "products");

                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        string fileName =
                            Guid.NewGuid().ToString() +
                            Path.GetExtension(file.FileName);

                        string filePath =
                            Path.Combine(uploadsFolder, fileName);

                        using (var stream =
                            new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        product.Images.Add(new ProductImage
                        {
                            ImageUrl =
                                "/uploads/products/" + fileName
                        });
                    }
                }

                foreach (var file in model.ImageFiles)
                {
                    string uploadsFolder = Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "products");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string fileName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(file.FileName);

                    string filePath =
                        Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(
                        filePath,
                        FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    product.Images.Add(new ProductImage
                    {
                        ImageUrl =
                            "/uploads/products/" + fileName
                    });
                }
            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.SizeStocks)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product != null)
            {
                _context.ProductImages.RemoveRange(product.Images);
                _context.ProductSizeStocks.RemoveRange(product.SizeStocks);

                _context.Products.Remove(product);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void UpdateSizeStock(
            Product product,
            string size,
            int stock)
        {
            var existing = product.SizeStocks
                .FirstOrDefault(x => x.Size == size);

            if (existing != null)
            {
                existing.Stock = stock;
            }
            else
            {
                product.SizeStocks.Add(new ProductSizeStock
                {
                    Size = size,
                    Stock = stock
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            var image = await _context.ProductImages
                .FirstOrDefaultAsync(x => x.Id == imageId);

            if (image == null)
                return NotFound();

            _context.ProductImages.Remove(image);

            await _context.SaveChangesAsync();

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}