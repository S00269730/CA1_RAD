using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Week2Lab1ConsoleApp2026
{
    // composite primary key made from the two foreign keys
    [PrimaryKey("SupplierID", new[] { "ProductID" })]
    public class SupplierProduct
    {
        [Key, Column(Order = 0)]
        [ForeignKey("FK_Supplier")]
        public int SupplierID { get; set; }
        [Key, Column(Order = 1)]
        [ForeignKey("FK_Product")]
        public int ProductID { get; set; }
        public DateTime DataFirstSupplied { get; set; }
        public virtual Supplier FK_Supplier { get; set; }
        public virtual Product FK_Product { get; set; }
    }
}
