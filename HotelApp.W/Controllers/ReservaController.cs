using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelApp.W.Controllers
{
    public sealed class ReservaController : CrudControllerBase<Reserva>
    {
        private readonly IClienteBL _clienteBL;
        private readonly IHabitacionBL _habitacionBL;

        public ReservaController(IReservaBL reservaBL, IClienteBL clienteBL, IHabitacionBL habitacionBL)
            : base(new CrudMvcDelegados<Reserva>(
                reservaBL.ObtenerTodosAsync,
                reservaBL.ObtenerPorIdAsync,
                r => reservaBL.CrearAsync(r),
                r => reservaBL.ActualizarAsync(r),
                reservaBL.EliminarAsync,
                r => $"la reserva #{r.IdReserva}"))
        {
            _clienteBL = clienteBL;
            _habitacionBL = habitacionBL;
        }

        protected override bool NotFoundSiActualizarFalla => true;
        protected override bool ModelStateErrorAlGuardar => true;

        protected override Reserva NuevoModelo() => new()
        {
            FechaEntrada = DateTime.Today,
            FechaSalida = DateTime.Today.AddDays(1),
        };

        // Llena las listas desplegables de clientes y habitaciones del formulario.
        protected override async Task CargarListasAsync(Reserva? reserva)
        {
            var clientes = (await _clienteBL.GetAllAsync())
                .Select(c => new { c.IdCliente, Texto = $"{c.Nombre} {c.Apellido} · {c.Cedula}" });
            var habitaciones = (await _habitacionBL.GetAllAsync())
                .Select(h => new
                {
                    h.IdHabitacion,
                    Texto = $"{h.Numero} · {(h.Tipo == TipoHabitacionValor.SinDefinir ? "Habitación" : h.Tipo.ToString())} · {h.PrecioNoche:N2} por noche"
                            + (h.Disponible ? "" : " (no disponible)"),
                });

            ViewBag.Clientes = new SelectList(clientes, "IdCliente", "Texto", reserva?.IdCliente);
            ViewBag.Habitaciones = new SelectList(habitaciones, "IdHabitacion", "Texto", reserva?.IdHabitacion);
        }
    }
}
