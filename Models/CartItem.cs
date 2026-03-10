using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YoussefWebApp.Models
{
    public class CartItem
    {
        [Key] // بيعرف الداتابيز إن ده الـ Primary Key
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")] // بيربط الخانة دي بجدول المنتجات
        public Product? Product { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        [Required]
        public string AppUserId { get; set; } = string.Empty;

        [ForeignKey("AppUserId")] // بيربط الخانة دي بجدول المستخدمين (Identity)
        public AppUser? AppUser { get; set; }
    }
}
