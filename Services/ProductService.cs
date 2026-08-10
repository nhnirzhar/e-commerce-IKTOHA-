using IKTOHA.Web.Data;
using IKTOHA.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IKTOHA.Web.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        // FIXED: LOAD EVERYTHING
        public async Task<List<Product>> GetAll()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.SizeStocks)
                .ToListAsync();
        }

        // FIXED: LOAD EVERYTHING FOR DETAILS PAGE
        public async Task<Product?> GetById(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.SizeStocks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}