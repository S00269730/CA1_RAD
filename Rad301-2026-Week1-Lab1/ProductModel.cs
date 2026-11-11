namespace Rad301_2026_Week1_Lab1
{
    public class ProductModel
    {
        public List<Category> Categories = new List<Category>()
        {
            new Category { id = 1, Description = "Hardware" },
            new Category { id = 2, Description = "Electrical Appliances" }
        };

        public List<Product> Products = new List<Product>()
        {
            new Product { ProductID = 1, Description = "9'' Nails", QuantityInStock = 200, UnitPrice = 0.10f, CategoryID = 1 },
            new Product { ProductID = 2, Description = "9'' Bolts", QuantityInStock = 120, UnitPrice = 0.20f, CategoryID = 1 },
            new Product { ProductID = 3, Description = "Chimney Hoover", QuantityInStock = 10, UnitPrice = 100.50f, CategoryID = 2 },
            new Product { ProductID = 4, Description = "Washing Machine", QuantityInStock = 7, UnitPrice = 399.99f, CategoryID = 2 }
        };

        public List<Supplier> Suppliers = new List<Supplier>()
        {
            new Supplier { SupplierID = 1, SupplierName = "Parts 1", SupplierAddressLine1 = "Addr 11", AddressLine2 = "Addr 21" },
            new Supplier { SupplierID = 2, SupplierName = "Parts 2", SupplierAddressLine1 = "Addr 11", AddressLine2 = "Addr 21" }
        };

        public List<SupplierProduct> SupplierProducts = new List<SupplierProduct>()
        {
            new SupplierProduct { SupplierID = 1, ProductID = 1, DateFirstSupplied = new DateTime(2012, 12, 12) },
            new SupplierProduct { SupplierID = 1, ProductID = 2, DateFirstSupplied = new DateTime(2013, 1, 6) },
            new SupplierProduct { SupplierID = 2, ProductID = 3, DateFirstSupplied = new DateTime(2017, 9, 9) },
            new SupplierProduct { SupplierID = 2, ProductID = 4, DateFirstSupplied = new DateTime(2017, 9, 10) }
        };
    }

    public class Supplier
    {
        public int SupplierID { get; set; } // PK
        public string SupplierName { get; set; } = "";
        public string SupplierAddressLine1 { get; set; } = "";
        public string AddressLine2 { get; set; } = "";
    }

    public class Product
    {
        public int ProductID { get; set; } // PK
        public string Description { get; set; } = "";
        public int QuantityInStock { get; set; }
        public float UnitPrice { get; set; }
        public int CategoryID { get; set; } // FK to Category
    }

    public class Category
    {
        public int id { get; set; } // PK
        public string Description { get; set; } = "";
    }

    public class SupplierProduct
    {
        public int SupplierID { get; set; }
        public int ProductID { get; set; }
        public DateTime DateFirstSupplied { get; set; }
    }
}
