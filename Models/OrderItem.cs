namespace YoussefWebApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public decimal Price { get; set; } // السعر وقت الشراء (عشان لو السعر اتغير بعدين)
        public int Quantity { get; set; }
    }
}
