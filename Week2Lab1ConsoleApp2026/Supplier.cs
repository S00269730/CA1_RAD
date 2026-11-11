using System.ComponentModel.DataAnnotations;

namespace Week2Lab1ConsoleApp2026
{
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddressLine1 { get; set; }
        public string SupplierAddressLine2 { get; set; }
    }
}
