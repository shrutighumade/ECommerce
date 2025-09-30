using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Api.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "varchar(100)")]  // ✅ Fix for MySQL
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")] // ✅ decimal precision
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [Column(TypeName = "varchar(500)")]  // ✅ Fix for MySQL
        public string Description { get; set; } = string.Empty;
    }
}
