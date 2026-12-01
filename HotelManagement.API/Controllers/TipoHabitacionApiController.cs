using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>API REST del catálogo de tipos de habitación.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class TipoHabitacionApiController : ApiCrudControllerBase<TipoHabitacion, TipoHabitacion>
    {
        public TipoHabitacionApiController(ITipoHabitacionBL tipoHabitacionBL)
            : base(new CrudApiDelegados<TipoHabitacion, TipoHabitacion>(
                tipoHabitacionBL.ObtenerTodosAsync,
                tipoHabitacionBL.ObtenerPorIdAsync,
                t => tipoHabitacionBL.CrearAsync(t),
                t => tipoHabitacionBL.ActualizarAsync(t),
                tipoHabitacionBL.EliminarAsync,
                t => t.IdTipoHabitacion,
                t => t.IdTipoHabitacion = 0))
        {
        }
    }
}
