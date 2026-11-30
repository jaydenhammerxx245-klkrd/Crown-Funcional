using HotelApp.W.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HotelApp.W.Controllers
{
    public class AccountController : Controller
    {
        private readonly AdminCredentialsOptions _credenciales;

        public AccountController(IOptions<AdminCredentialsOptions> credenciales)
        {
            _credenciales = credenciales.Value;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.Equals(model.NombreUsuario, _credenciales.NombreUsuario, StringComparison.Ordinal) &&
                string.Equals(model.Clave, _credenciales.Clave, StringComparison.Ordinal))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View(model);
        }

        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ViewBag.Mensaje = "Contraseña actualizada correctamente.";
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Logout()
        {
            return View();
        }
    }
}
