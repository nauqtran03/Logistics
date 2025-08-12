namespace Logistics.Models
{
    public class Drivers
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Liên kết đến bảng Users
        public Users User { get; set; }

        public bool IsAvailable { get; set; } // Có đang rảnh không
        public string LicenseNumber { get; set; }
        public string LicenseType { get; set; } // A1, B2, C...
        public DateTime LicenseExpiry { get; set; }

        public ICollection<Orders> Orders { get; set; }
    }
}
