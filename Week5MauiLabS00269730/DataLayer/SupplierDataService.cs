using Microsoft.EntityFrameworkCore;
using ProductModel2026;
using System.Linq.Expressions;

namespace Week5MauiLabS00269730.DataLayer
{
    public class SupplierDataService : ISupplier<Supplier>
    {
        private readonly MauiProductContext _context;
        public SupplierDataService(MauiProductContext productContext)
        {
            _context = productContext;
        }

        public Task<List<Supplier>> GetAll()
        {
            return _context.Suppliers
                .Include(s => s.Products)
                .ToListAsync();
        }

        public Task Add(Supplier entity)
        {
            _context.Suppliers.Add(entity);
            return _context.SaveChangesAsync();
        }

        public Task AddSupplierProduct(Product product)
        {
            // the product already has the supplier in its Suppliers list,
            // so EF also adds the row in the SupplierProducts table
            _context.Products.Add(product);
            return _context.SaveChangesAsync();
        }

        public Task<List<Category>> GetCategories()
        {
            return _context.Categories.ToListAsync();
        }

        public Task AddRange(IEnumerable<Supplier> entities)
        {
            throw new NotImplementedException();
        }

        public Task<List<Supplier>> Find(Expression<Func<Supplier, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Task<Supplier> Get(int id)
        {
            throw new NotImplementedException();
        }

        public Task Remove(Supplier entity)
        {
            throw new NotImplementedException();
        }

        public Task RemoveRange(IEnumerable<Supplier> entities)
        {
            throw new NotImplementedException();
        }
    }
}
