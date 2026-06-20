using Azure.Identity;
using Azure.Messaging.ServiceBus;
using CustomerApi.Data;
using CustomerApi.Models;
using Newtonsoft.Json;

namespace CustomerApi.Service
{
    public class CustomerService : ICustomer
    {
        private ApiDbContext _dbContext;

        public CustomerService()
        {
            _dbContext = new ApiDbContext();
        }
        public async Task AddCustomer(Customer customer)
        {
            var vehicle = _dbContext.Vehicles.FirstOrDefault(x => x.Id == customer.VehicleId);
            if (vehicle == null)
            {
                await _dbContext.Vehicles.AddAsync(customer.Vehicle);
                await _dbContext.SaveChangesAsync();
            }
            customer.Vehicle = null;
            await _dbContext.Customers.AddAsync(customer);
            await _dbContext.SaveChangesAsync();

            //send to queue
            //string fullyQualifiedNamespace = "https://vehicletestdrive1.servicebus.windows.net/vehicletestdrivequeue";
            string ConnectionString = "XXXXX"; // take from azure portal
            string queueName = "XXXXX";

            // since ServiceBusClient implements IAsyncDisposable we create it with "await using"
            //  await using ServiceBusClient client = new(fullyQualifiedNamespace, new DefaultAzureCredential());
            await using var client = new ServiceBusClient(ConnectionString);
            // create the sender
            ServiceBusSender sender = client.CreateSender(queueName);

            // create a message that we can send. UTF-8 encoding is used when providing a string.
            var data = JsonConvert.SerializeObject(customer);
            ServiceBusMessage message = new(data);

            // send the message
            await sender.SendMessageAsync(message);
        }
    }
}
