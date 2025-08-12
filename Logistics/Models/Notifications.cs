namespace Logistics.Models
{
    public class Notifications
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Ai nhận thông báo
        public Users User { get; set; }

        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
