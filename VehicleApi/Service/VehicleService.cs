using Microsoft.EntityFrameworkCore;
using VehicleApi.Data;
using VehicleApi.Models;

namespace VehicleApi.Service
{
    public class VehicleService : IVehicle
    {
        private ApiDbContext _dbContext;
        public VehicleService()
        {
            _dbContext = new ApiDbContext();
        }
        public async Task AddVehicle(Vehicle vehicle)
        {
            await _dbContext.Vehicles.AddAsync(vehicle);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteVehicle(int vehicleId)
        {
            var vehicle = await _dbContext.Vehicles.FindAsync(vehicleId);
            _dbContext.Vehicles.Remove(vehicle!);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Vehicle> GetVehicle(int vehicleId)
        {
            var vehicle = await _dbContext.Vehicles.FindAsync(vehicleId);
            return vehicle!;
        }

        public async Task<IEnumerable<Vehicle>> GetVehicles()
        {
            return await _dbContext.Vehicles.ToListAsync();
        }

        public async Task UpdateVehicle(int vehicleId, Vehicle vehicle)
        {
            var existingVehicle = await _dbContext.Vehicles.FindAsync(vehicleId);
            existingVehicle!.Name = vehicle.Name;
            existingVehicle.Color = vehicle.Color;
            existingVehicle.Width = vehicle.Width;
            existingVehicle.Length = vehicle.Length;
            existingVehicle.MaxSpeed = vehicle.MaxSpeed;

            _dbContext.Update(existingVehicle);
            await _dbContext.SaveChangesAsync();
        }
    }
}
