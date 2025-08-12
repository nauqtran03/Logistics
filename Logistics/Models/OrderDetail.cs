namespace Logistics.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }

        // Khóa ngoại đến Orders
        public int OrderId { get; set; }
        public Orders Order { get; set; }

        // Khóa ngoại đến Services (hoặc Products nếu có)
        public int ServiceId { get; set; }
        public Services Service { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total => Quantity * Price;
    }
}
