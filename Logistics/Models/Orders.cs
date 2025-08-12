namespace Logistics.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customers Customer { get; set; }

        public int? DriverId { get; set; }
        public Drivers Driver { get; set; }

        public int? VehicleId { get; set; }
        public Vehicles Vehicle { get; set; }

        public int ServiceId { get; set; }
        public Services Service { get; set; }

        public string PickupLocation { get; set; }
        public string DropoffLocation { get; set; }
        public double Distance { get; set; }
        public double Price { get; set; }
        public string Status { get; set; } // Pending, Assigned, InProgress, Completed

        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
