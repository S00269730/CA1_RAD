using Microsoft.EntityFrameworkCore;
using Tracker.WebAPIClient;
using Week32026.BusinessModel;

namespace Week3consoleApp2026.S00269730
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ActivityAPIClient.Track(StudentID: "S00269730", StudentName: "Yevhen Hurianov",
                activityName: "Rad301 2026 Week 3 Lab 1",
                Task: "Seeding and using test Data");

            using (ProductDBContext db = new ProductDBContext(new DbContextOptions<ProductDBContext>()))
            {
                // no IDs here, the identity columns make them,
                // and the product gets the new category's ID through the navigation property
                db.Categories.Add(new Category
                {
                    Description = "Accessories",
                    Products = new List<Product>()
                    {
                        new Product { Description = "Bow Tie", dateFirstIssued = DateTime.Now, QuantityInStock = 200, UnitPrice = 12.99f }
                    }
                });
                db.SaveChanges();

                foreach (var item in db.Categories.Include(p => p.Products))
                {
                    Console.WriteLine($"{item.Description}");
                    foreach (var product in item.Products)
                    {
                        Console.WriteLine($"    {product.Description}");
                    }
                }
                Console.ReadKey();
            }
        }
    }
}
