namespace YoussefWebApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // رجالي، حريمي، إلخ

        // دي عشان لو حبيت تجيب كل منتجات القسم ده مرة واحدة
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}