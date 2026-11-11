using Microsoft.EntityFrameworkCore;
using Tracker.WebAPIClient;

namespace Week2Lab1ConsoleApp2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ActivityAPIClient.Track(StudentID: "S00269730", StudentName: "Yevhen Hurianov",
                activityName: "Rad301 2026 Week 2 Lab 1", Task: "Lab finished");

            list_categories();
            list_products();
            list_products(100);
            list_product_value();
            list_category_products("Hardware");
            list_supplier_parts();

            add_supplier_with_product();
            list_supplier_parts();

            Console.ReadKey();
        }

        static void list_categories()
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                Console.WriteLine("\n--- All Categories ---");
                foreach (var item in db.Categories)
                {
                    Console.WriteLine($"{item.CategoryID} {item.Description}");
                }
            }
        }

        static void list_products()
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                Console.WriteLine("\n--- All Products ---");
                foreach (var item in db.Products)
                {
                    Console.WriteLine($"{item.ProductID} {item.Description} Qty {item.QuantityInStock} Price {item.UnitPrice}");
                }
            }
        }

        static void list_products(int UpperLimit)
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                Console.WriteLine($"\n--- Products with Quantity <= {UpperLimit} ---");
                var products = db.Products.Where(p => p.QuantityInStock <= UpperLimit);
                foreach (var item in products)
                {
                    Console.WriteLine($"{item.Description} Qty {item.QuantityInStock}");
                }
            }
        }

        static void list_product_value()
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                Console.WriteLine("\n--- Products with their total value ---");
                var values = db.Products
                    .Select(p => new { p.Description, TotalValue = p.QuantityInStock * p.UnitPrice });
                foreach (var item in values)
                {
                    Console.WriteLine($"{item.Description} total value {item.TotalValue:0.00}");
                }
            }
        }

        static void list_category_products(string Category)
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                Console.WriteLine($"\n--- Products in the {Category} Category ---");
                var products = db.Products.Where(p => p.associatedCategory.Description == Category);
                foreach (var item in products)
                {
                    Console.WriteLine($"{item.Description}");
                }
            }
        }

        static void list_supplier_parts()
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                Console.WriteLine("\n--- Suppliers and their Parts ---");
                var supplierParts = db.SupplierProducts
                    .Include(sp => sp.FK_Supplier)
                    .Include(sp => sp.FK_Product)
                    .OrderBy(sp => sp.FK_Supplier.SupplierName);
                foreach (var item in supplierParts)
                {
                    Console.WriteLine($"{item.FK_Supplier.SupplierName} supplies {item.FK_Product.Description}");
                }
            }
        }

        static void add_supplier_with_product()
        {
            using (BusinessContext db = new BusinessContext(new DbContextOptions<BusinessContext>()))
            {
                // only add it once so running the app again does not make duplicates
                if (db.Suppliers.Any(s => s.SupplierName == "Tools Direct"))
                {
                    Console.WriteLine("\nTools Direct is already in the database");
                    return;
                }

                Supplier newSupplier = new Supplier
                {
                    SupplierName = "Tools Direct",
                    SupplierAddressLine1 = "Main Street",
                    SupplierAddressLine2 = "Sligo"
                };
                Product newProduct = new Product
                {
                    Description = "Claw Hammer",
                    UnitPrice = 12.5f,
                    QuantityInStock = 50,
                    CategoryID = 1,
                    dateFirstIssued = DateTime.Now.AddDays(5)
                };

                db.Add(newSupplier);
                db.Add(newProduct);
                db.Add(new SupplierProduct
                {
                    FK_Supplier = newSupplier,
                    FK_Product = newProduct,
                    DataFirstSupplied = DateTime.Now
                });
                db.SaveChanges();

                Console.WriteLine($"\nAdded supplier {newSupplier.SupplierID} {newSupplier.SupplierName} with product {newProduct.ProductID} {newProduct.Description}");
            }
        }
    }
}
