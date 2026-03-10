using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YoussefWebApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")] // عشان الداتابيز تفهم إن ده سعر بدقة عالية
        public decimal Price { get; set; }

        [Required]
        public string Sku { get; set; } = string.Empty;

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        // الربط مع جدول الأقسام
        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}