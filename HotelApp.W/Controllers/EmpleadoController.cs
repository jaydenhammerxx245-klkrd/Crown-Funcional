using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;

namespace HotelApp.W.Controllers
{
    public sealed class EmpleadoController : CrudControllerBase<Empleado>
    {
        public EmpleadoController(IEmpleadoBL empleadoBL)
            : base(new CrudMvcDelegados<Empleado>(
                empleadoBL.GetAllAsync,
                empleadoBL.GetByIdAsync,
                e => empleadoBL.AddAsync(e),
                e => empleadoBL.UpdateAsync(e),
                empleadoBL.DeleteAsync,
                e => $"al empleado {e.Nombre} {e.Apellido}"))
        {
        }

        protected override bool NotFoundSiActualizarFalla => true;
    }
}
