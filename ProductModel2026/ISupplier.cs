namespace ProductModel2026
{
    public interface ISupplier<T> : IRepository<T> where T : Supplier
    {
        Task AddSupplierProduct(Product product);
        Task<List<Category>> GetCategories();
    }
}
