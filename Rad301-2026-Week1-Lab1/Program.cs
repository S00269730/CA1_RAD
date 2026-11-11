using Tracker.WebAPIClient;

namespace Rad301_2026_Week1_Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ActivityAPIClient.Track(StudentID: "S00269730", StudentName: "Yevhen Hurianov",
                activityName: "Rad301 2026 Week 1 Lab 1 Part 2",
                Task: "Designing classes Model");

            ProductModel model = new ProductModel();
            Console.WriteLine("Product Model created: {0} categories, {1} products, {2} suppliers, {3} supplier products",
                model.Categories.Count, model.Products.Count, model.Suppliers.Count, model.SupplierProducts.Count);

            ActivityAPIClient.Track(StudentID: "S00269730", StudentName: "Yevhen Hurianov",
                activityName: "Rad301 2026 Week 1 Lab 1 Part 2",
                Task: "Starting Queries");

            // 12. all the categories
            Console.WriteLine("\nAll Categories");
            foreach (var c in model.Categories)
                Console.WriteLine("{0} {1}", c.id, c.Description);

            // 13. all the products
            Console.WriteLine("\nAll Products");
            foreach (var p in model.Products)
                Console.WriteLine("{0} {1} Qty {2} Price {3:0.00}", p.ProductID, p.Description, p.QuantityInStock, p.UnitPrice);

            // 14. products with quantity <= 100
            Console.WriteLine("\nProducts with Quantity <= 100");
            var lowStock = model.Products.Where(p => p.QuantityInStock <= 100);
            foreach (var p in lowStock)
                Console.WriteLine("{0} Qty {1}", p.Description, p.QuantityInStock);

            // 15. total value = quantity * unit price
            Console.WriteLine("\nProducts with their total value");
            var productValues = model.Products
                .Select(p => new { p.Description, TotalValue = p.QuantityInStock * p.UnitPrice });
            foreach (var p in productValues)
                Console.WriteLine("{0} total value {1:0.00}", p.Description, p.TotalValue);

            // 16. products in the Hardware category (join on CategoryID)
            Console.WriteLine("\nProducts in the Hardware Category");
            var hardwareProducts = from p in model.Products
                                   join c in model.Categories on p.CategoryID equals c.id
                                   where c.Description == "Hardware"
                                   select p;
            foreach (var p in hardwareProducts)
                Console.WriteLine("{0}", p.Description);

            // 17. suppliers and their parts, SupplierProducts links the two lists
            Console.WriteLine("\nSuppliers and their Parts ordered by supplier name");
            var supplierParts = from s in model.Suppliers
                                join sp in model.SupplierProducts on s.SupplierID equals sp.SupplierID
                                join p in model.Products on sp.ProductID equals p.ProductID
                                orderby s.SupplierName
                                select new { s.SupplierName, p.Description, sp.DateFirstSupplied };
            foreach (var item in supplierParts)
                Console.WriteLine("{0} supplies {1} since {2:dd/MM/yyyy}", item.SupplierName, item.Description, item.DateFirstSupplied);

            Console.ReadKey();
        }
    }
}
