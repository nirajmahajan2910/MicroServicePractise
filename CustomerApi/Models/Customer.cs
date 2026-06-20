namespace CustomerApi.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;

        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }
    }
}
