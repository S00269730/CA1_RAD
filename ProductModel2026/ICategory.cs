using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductModel2026
{
    public interface ICategory<T> : IRepository<T> where T : Category
    {
        // Might want to implement specific Product functionality Later
        Task UpdateCurrentProduct();
        Task CancelProductChanges(Product product);
    }
}
