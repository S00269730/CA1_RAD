using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Configuration;

namespace Week2Lab1ConsoleApp2026
{
    public class BusinessContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<SupplierProduct> SupplierProducts { get; set; }

        public BusinessContext()
        {
        }

        public BusinessContext(DbContextOptions<BusinessContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //hard code or use the config manager
            var myconnectionstring = ConfigurationManager.ConnectionStrings["Rad301Week2Lab2026Connection"].ConnectionString;

            optionsBuilder.UseSqlServer(myconnectionstring)
                .LogTo(Console.WriteLine,
                    new[] { DbLoggerCategory.Database.Command.Name },
                    LogLevel.Information)
                .EnableSensitiveDataLogging(true);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasData(new Category[] {
                    new Category { CategoryID = 1, Description = "Hardware" },
                    new Category { CategoryID = 2, Description = "Electrical Appliances" }
                });

            // suppliers and products first, SupplierProducts uses their IDs
            modelBuilder.Entity<Supplier>()
                .HasData(new Supplier[] {
                    new Supplier { SupplierID = 1, SupplierName = "Joe bloggs", SupplierAddressLine1 = "The Coop", SupplierAddressLine2 = "Copersville" },
                    new Supplier { SupplierID = 2, SupplierName = "Mary Quant", SupplierAddressLine1 = "Priory Road", SupplierAddressLine2 = "Paris" }
                });

            modelBuilder.Entity<Product>()
                .HasData(new Product[] {
                    new Product { ProductID = 1, CategoryID = 1, Description = "9 inch nails", UnitPrice = 0.1f, QuantityInStock = 200, dateFirstIssued = new DateTime(2019, 12, 7).AddDays(6) },
                    new Product { ProductID = 2, CategoryID = 1, Description = "9 inch bolts", UnitPrice = 0.2f, QuantityInStock = 120, dateFirstIssued = new DateTime(2019, 12, 15).AddDays(2) },
                    new Product { ProductID = 3, CategoryID = 2, Description = "Chimney Hoover", UnitPrice = 100.5f, QuantityInStock = 10, dateFirstIssued = new DateTime(2019, 12, 10).AddDays(11) },
                    new Product { ProductID = 4, CategoryID = 2, Description = "Washing Machine", UnitPrice = 399.99f, QuantityInStock = 7, dateFirstIssued = new DateTime(2019, 12, 9).AddDays(11) }
                });

            modelBuilder.Entity<SupplierProduct>()
                .HasData(new SupplierProduct[] {
                    new SupplierProduct { SupplierID = 1, ProductID = 1, DataFirstSupplied = new DateTime(2019, 12, 7) },
                    new SupplierProduct { SupplierID = 1, ProductID = 2, DataFirstSupplied = new DateTime(2019, 12, 15) },
                    new SupplierProduct { SupplierID = 2, ProductID = 3, DataFirstSupplied = new DateTime(2019, 12, 10) },
                    new SupplierProduct { SupplierID = 2, ProductID = 4, DataFirstSupplied = new DateTime(2019, 12, 9) }
                });
        }
    }
}
