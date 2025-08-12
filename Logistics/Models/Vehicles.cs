namespace Logistics.Models
{
    public class Vehicles
    {
        public int Id { get; set; }
        public string Type { get; set; } // Xe con, Xe tải, Xe container, Xe máy
        public string LicensePlate { get; set; }
        public bool IsAvailable { get; set; }
        public double Capacity { get; set; } // Tải trọng
        public DateTime RegistrationExpiry { get; set; }

        public ICollection<Orders> Orders { get; set; }
    }
}
