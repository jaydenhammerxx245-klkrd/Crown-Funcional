using HotelManagement.BL.Services;
using HotelManagement.Entities;
using HotelManagement.Tests.Fakes;

namespace HotelManagement.Tests
{
    /// <summary>El panel de inicio obtiene sus métricas de la capa de negocio.</summary>
    public class DashboardBLTests
    {
        [Fact]
        public async Task DashboardBL_CalculaResumenDelPanel()
        {
            var reservas = new ReservaRepositorioFalso();
            var habitaciones = new HabitacionRepositorioFalso();
            var clientes = new ClienteRepositorioFalso();
            var empleados = new EmpleadoRepositorioFalso();

            await habitaciones.AgregarAsync(new Habitacion { Numero = "101", PrecioNoche = 100m, Disponible = true });
            await habitaciones.AgregarAsync(new Habitacion { Numero = "102", PrecioNoche = 100m, Disponible = false });
            await clientes.AgregarAsync(new Cliente { Nombre = "Ana", Apellido = "Gil" });
            await empleados.AgregarAsync(new Empleado { Nombre = "Luis", Apellido = "Pérez" });
            await reservas.AgregarAsync(new Reserva
            {
                IdCliente = 1,
                IdHabitacion = 1,
                FechaEntrada = DateTime.Today.AddDays(1),
                FechaSalida = DateTime.Today.AddDays(3),
                Total = 250m,
            });

            var dashboard = new DashboardBL(
                new ReservaBL(reservas, habitaciones, clientes),
                new HabitacionBL(habitaciones, reservas),
                new ClienteBL(clientes, reservas),
                new EmpleadoBL(empleados));

            var resumen = await dashboard.ObtenerResumenAsync();

            Assert.Equal(1, resumen.Reservas);
            Assert.Equal(2, resumen.Habitaciones);
            Assert.Equal(1, resumen.HabitacionesDisponibles);
            Assert.Equal(1, resumen.Clientes);
            Assert.Equal(1, resumen.Empleados);
            Assert.Equal(250m, resumen.IngresosReservados);
            Assert.Single(resumen.ProximasReservas);
        }
    }
}
