using ReservationApi.Models;

namespace ReservationApi.Service
{
    public interface IReservation
    {
        Task<IEnumerable<Reservation>> GetReservations();
    }
}
