using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelApp.W.Controllers
{
    public sealed class PisoController : CrudControllerBase<Piso>
    {
        private readonly IBuildBL _buildBL;

        public PisoController(IPisoBL pisoBL, IBuildBL buildBL)
            : base(new CrudMvcDelegados<Piso>(
                pisoBL.ObtenerTodosAsync,
                pisoBL.ObtenerPorIdAsync,
                p => pisoBL.CrearAsync(p),
                p => pisoBL.ActualizarAsync(p),
                pisoBL.EliminarAsync,
                p => $"el piso \"{p.Nombre}\""))
        {
            _buildBL = buildBL;
        }

        protected override async Task CargarListasAsync(Piso? entidad)
        {
            var builds = await _buildBL.ObtenerTodosAsync();
            ViewBag.Builds = new SelectList(builds, nameof(Build.IdBuild), nameof(Build.Nombre), entidad?.IdBuild);
        }

        protected override async Task CargarIndexAsync()
        {
            var hoteles = await _buildBL.ObtenerTodosAsync();
            ViewBag.Hoteles = hoteles.ToDictionary(h => h.IdBuild, h => h.Nombre);
        }
    }
}
