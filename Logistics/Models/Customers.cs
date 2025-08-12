namespace Logistics.Models
{
    public class Customers
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Liên kết đến bảng Users
        public Users User { get; set; }

        public string Address { get; set; }
        public ICollection<Orders> Orders { get; set; }
    }
}
