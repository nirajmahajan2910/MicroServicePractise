using VehicleApi.Models;

namespace VehicleApi.Service
{
    public interface IVehicle
    {
        Task<IEnumerable<Vehicle>> GetVehicles();
        Task<Vehicle> GetVehicle(int vehicleId);
        Task AddVehicle(Vehicle vehicle);
        Task UpdateVehicle(int vehicleId, Vehicle vehicle);
        Task DeleteVehicle(int vehicleId);

    }
}
