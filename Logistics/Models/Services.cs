namespace Logistics.Models
{
    public class Services
    {
        public int Id { get; set; }
        public string Name { get; set; } // Dịch vụ xe con, xe tải...
        public string Description { get; set; }
        public double BasePrice { get; set; }

        public ICollection<Orders> Orders { get; set; }
    }
}
