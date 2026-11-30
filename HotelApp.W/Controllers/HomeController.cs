using HotelApp.W.Models;
using HotelManagement.BL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HotelApp.W.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDashboardBL _dashboardBL;

        public HomeController(IDashboardBL dashboardBL)
        {
            _dashboardBL = dashboardBL;
        }

        /// <summary>Panel de inicio: el controlador solo traduce el resumen a la vista.</summary>
        public async Task<IActionResult> Index()
        {
            var resumen = await _dashboardBL.ObtenerResumenAsync();

            var modelo = new InicioViewModel
            {
                Reservas = resumen.Reservas,
                Habitaciones = resumen.Habitaciones,
                HabitacionesDisponibles = resumen.HabitacionesDisponibles,
                Clientes = resumen.Clientes,
                Empleados = resumen.Empleados,
                IngresosReservados = resumen.IngresosReservados,
                ProximasReservas = resumen.ProximasReservas,
            };

            return View(modelo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
