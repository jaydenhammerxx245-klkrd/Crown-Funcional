using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;

namespace HotelApp.W.Controllers
{
    /// <summary>Mantenimiento del catálogo de tipos de habitación.</summary>
    public sealed class TipoHabitacionController : CrudControllerBase<TipoHabitacion>
    {
        public TipoHabitacionController(ITipoHabitacionBL tipoHabitacionBL)
            : base(new CrudMvcDelegados<TipoHabitacion>(
                tipoHabitacionBL.ObtenerTodosAsync,
                tipoHabitacionBL.ObtenerPorIdAsync,
                t => tipoHabitacionBL.CrearAsync(t),
                t => tipoHabitacionBL.ActualizarAsync(t),
                tipoHabitacionBL.EliminarAsync,
                t => $"el tipo \"{t.Nombre}\""))
        {
        }

        protected override bool NotFoundSiActualizarFalla => true;
    }
}
