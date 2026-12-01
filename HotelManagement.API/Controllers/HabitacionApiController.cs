using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>API REST de habitaciones.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public sealed class HabitacionApiController : ApiCrudControllerBase<Habitacion, Habitacion>
    {
        public HabitacionApiController(IHabitacionBL habitacionBL)
            : base(new CrudApiDelegados<Habitacion, Habitacion>(
                habitacionBL.GetAllAsync,
                habitacionBL.GetByIdAsync,
                h => habitacionBL.AddAsync(h),
                h => habitacionBL.UpdateAsync(h),
                habitacionBL.DeleteAsync,
                h => h.IdHabitacion,
                h => h.IdHabitacion = 0,
                MapearRegla: ex => ProblemasApi.ReglaNegocio(ex, StatusCodes.Status409Conflict)))
        {
        }
    }
}
