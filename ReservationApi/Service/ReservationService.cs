using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ReservationApi.Data;
using ReservationApi.Models;
using System.Text.Json.Serialization;

namespace ReservationApi.Service
{
    public class ReservationService : IReservation
    {
        private ApiDbContext _dbContext;

        public ReservationService()
        {
            _dbContext = new ApiDbContext();
        }
        public async Task<IEnumerable<Reservation>> GetReservations()
        {
            string ConnectionString = "XXXXX"; // take from azure portal
            string queueName = "XXXXX";

            // since ServiceBusClient implements IAsyncDisposable we create it with "await using"
            await using var client = new ServiceBusClient(ConnectionString);

            // create a receiver that we can use to receive the message
            ServiceBusReceiver receiver = client.CreateReceiver(queueName);

            // the received message is a different type as it contains some service set properties
            IReadOnlyList<ServiceBusReceivedMessage> receivedMessages = await receiver.ReceiveMessagesAsync(10);

            if(receivedMessages != null)
            {
                foreach (ServiceBusReceivedMessage receivedMessage in receivedMessages)
                {
                    // get the message body as a string
                    string body = receivedMessage.Body.ToString();

                    var reservation = JsonConvert.DeserializeObject<Reservation>(body);

                    await _dbContext.Reservations.AddAsync(reservation!);
                    await _dbContext.SaveChangesAsync();
                    await receiver.CompleteMessageAsync(receivedMessage);
                }
            }
            
            

            return await _dbContext.Reservations.ToListAsync();
        }
    }
}
