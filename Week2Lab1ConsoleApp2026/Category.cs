using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Week2Lab1ConsoleApp2026
{
    [Table("Category")]
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        public string Description { get; set; }
        public virtual ICollection<Product> productsInCategory { get; set; }
    }
}
