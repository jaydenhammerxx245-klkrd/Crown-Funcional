using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelApp.W.Controllers.Api
{
    /// <summary>API REST de reservas. Aplica las reglas de negocio de ReservaBL.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public sealed class ReservaApiController : ApiCrudControllerBase<Reserva, Reserva>
    {
        public ReservaApiController(IReservaBL reservaBL)
            : base(new CrudApiDelegados<Reserva, Reserva>(
                reservaBL.ObtenerTodosAsync,
                reservaBL.ObtenerPorIdAsync,
                r => reservaBL.CrearAsync(r),
                r => reservaBL.ActualizarAsync(r),
                reservaBL.EliminarAsync,
                r => r.IdReserva,
                MapearRegla: ex => ProblemasApi.ReglaNegocio(ex, StatusCodes.Status422UnprocessableEntity)))
        {
        }
    }
}
