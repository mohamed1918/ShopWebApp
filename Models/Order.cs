using System.ComponentModel.DataAnnotations;
using YoussefWebApp.Models;

public class Order
{
    public int Id { get; set; }
    public string AppUserId { get; set; } = string.Empty;
    public AppUser? AppUser { get; set; }

    // خانات العنوان الجديدة
    [Required]
    public string City { get; set; } = string.Empty;
    [Required]
    public string StreetAddress { get; set; } = string.Empty;
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Pending";
    public List<OrderItem> OrderItems { get; set; } = new();
}