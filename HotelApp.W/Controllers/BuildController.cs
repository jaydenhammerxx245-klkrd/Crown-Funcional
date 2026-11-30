using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;

namespace HotelApp.W.Controllers
{
    public sealed class BuildController : CrudControllerBase<Build>
    {
        public BuildController(IBuildBL buildBL)
            : base(new CrudMvcDelegados<Build>(
                buildBL.ObtenerTodosAsync,
                buildBL.ObtenerPorIdAsync,
                b => buildBL.CrearAsync(b),
                b => buildBL.ActualizarAsync(b),
                buildBL.EliminarAsync,
                b => $"el bloque \"{b.Nombre}\""))
        {
        }
    }
}
