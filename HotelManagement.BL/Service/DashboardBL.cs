using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;

namespace HotelManagement.BL.Services
{
    /// <summary>
    /// Reúne los indicadores del inicio. Antes este cálculo estaba en HomeController;
    /// moverlo aquí respeta SRP y permite probarlo sin base de datos.
    /// </summary>
    public class DashboardBL : IDashboardBL
    {
        private readonly IReservaBL _reservaBL;
        private readonly IHabitacionBL _habitacionBL;
        private readonly IClienteBL _clienteBL;
        private readonly IEmpleadoBL _empleadoBL;

        public DashboardBL(
            IReservaBL reservaBL,
            IHabitacionBL habitacionBL,
            IClienteBL clienteBL,
            IEmpleadoBL empleadoBL)
        {
            _reservaBL = reservaBL;
            _habitacionBL = habitacionBL;
            _clienteBL = clienteBL;
            _empleadoBL = empleadoBL;
        }

        public async Task<ResumenInicio> ObtenerResumenAsync()
        {
            var reservas = await _reservaBL.ObtenerTodosAsync();
            var habitaciones = await _habitacionBL.GetAllAsync();
            var clientes = await _clienteBL.GetAllAsync();
            var empleados = await _empleadoBL.GetAllAsync();

            return new ResumenInicio
            {
                Reservas = reservas.Count,
                Habitaciones = habitaciones.Count,
                HabitacionesDisponibles = habitaciones.Count(h => h.Disponible),
                Clientes = clientes.Count,
                Empleados = empleados.Count,
                IngresosReservados = reservas.Sum(r => r.Total),
                ProximasReservas = reservas
                    .Where(r => r.FechaSalida.Date >= DateTime.Today)
                    .OrderBy(r => r.FechaEntrada)
                    .Take(5)
                    .ToList(),
            };
        }
    }
}
