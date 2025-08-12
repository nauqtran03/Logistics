using System.Data;

namespace Logistics.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; } // Tên đăng nhập duy nhất
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; } // Tài khoản hoạt động hay không
        public DateTime CreatedAt { get; set; }

        // Quan hệ
        public int RoleId { get; set; }
        public Roles Role { get; set; }

        public Drivers DriverProfile { get; set; }
        public Customers CustomerProfile { get; set;}
        // Quan hệ 1 User - nhiều Orders
        public ICollection<Orders> Orders { get; set; }

        // Quan hệ 1 User - nhiều Notifications
        public ICollection<Notifications> Notifications { get; set; }
    }
}
