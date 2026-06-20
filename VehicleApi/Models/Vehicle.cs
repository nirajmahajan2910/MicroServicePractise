namespace VehicleApi.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Color { get; set; } = default!;
        public int MaxSpeed { get; set; }
        public int Length { get; set; }
        public int Width { get; set; }
    }
}
