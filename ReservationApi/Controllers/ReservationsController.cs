using Microsoft.AspNetCore.Mvc;
using ReservationApi.Models;
using ReservationApi.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReservationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private IReservation _reservationService;
        public ReservationsController(IReservation reservationService)
        {
            _reservationService = reservationService;
        }
        // GET: api/<ReservationsController>
        [HttpGet]
        public async Task<IEnumerable<Reservation>> Get()
        {
            return await _reservationService.GetReservations();
        }
        
    }
}
