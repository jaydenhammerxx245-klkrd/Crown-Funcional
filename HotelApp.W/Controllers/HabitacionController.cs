using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelApp.W.Controllers
{
    public sealed class HabitacionController : CrudControllerBase<Habitacion>
    {
        private readonly IPisoBL _pisoBL;
        private readonly IBuildBL _buildBL;

        public HabitacionController(IHabitacionBL habitacionBL, IPisoBL pisoBL, IBuildBL buildBL)
            : base(new CrudMvcDelegados<Habitacion>(
                habitacionBL.GetAllAsync,
                habitacionBL.GetByIdAsync,
                h => habitacionBL.AddAsync(h),
                h => habitacionBL.UpdateAsync(h),
                habitacionBL.DeleteAsync,
                h => $"la habitación {h.Numero}"))
        {
            _pisoBL = pisoBL;
            _buildBL = buildBL;
        }

        protected override bool NotFoundSiActualizarFalla => true;
        protected override bool TempDataErrorAlEliminar => true;

        protected override Habitacion NuevoModelo() => new() { Disponible = true, Capacidad = 1 };

        protected override async Task CargarListasAsync(Habitacion? entidad)
        {
            var pisos = await _pisoBL.ObtenerTodosAsync();
            ViewBag.Pisos = new SelectList(pisos, nameof(Piso.IdPiso), nameof(Piso.Nombre), entidad?.IdPiso);
        }

        protected override async Task CargarIndexAsync()
        {
            var pisos = await _pisoBL.ObtenerTodosAsync();
            var hoteles = await _buildBL.ObtenerTodosAsync();
            var nombresHoteles = hoteles.ToDictionary(h => h.IdBuild, h => h.Nombre);

            ViewBag.Pisos = pisos.ToDictionary(
                p => p.IdPiso,
                p => $"{nombresHoteles.GetValueOrDefault(p.IdBuild, "Hotel")} · Piso {p.NumeroPiso}");
            ViewBag.Hoteles = hoteles;
        }
    }
}
