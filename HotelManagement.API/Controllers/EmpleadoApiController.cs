using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>API REST de empleados.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class EmpleadoApiController : ApiCrudControllerBase<Empleado, Empleado>
    {
        public EmpleadoApiController(IEmpleadoBL empleadoBL)
            : base(new CrudApiDelegados<Empleado, Empleado>(
                empleadoBL.GetAllAsync,
                empleadoBL.GetByIdAsync,
                e => empleadoBL.AddAsync(e),
                e => empleadoBL.UpdateAsync(e),
                empleadoBL.DeleteAsync,
                e => e.IdEmpleado,
                e => e.IdEmpleado = 0))
        {
        }
    }
}
