namespace Logistics.Models
{
    public class Roles
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Users> Users { get; set; }
    }
}
