using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;

namespace HotelApp.W.Controllers
{
    public sealed class UsuarioController : CrudControllerBase<Usuario>
    {
        public UsuarioController(IUsuarioBL usuarioBL)
            : base(new CrudMvcDelegados<Usuario>(
                usuarioBL.ObtenerTodosAsync,
                usuarioBL.ObtenerPorIdAsync,
                u => usuarioBL.CrearAsync(u),
                u => usuarioBL.ActualizarAsync(u),
                usuarioBL.EliminarAsync,
                u => $"el usuario \"{u.NombreUsuario}\""))
        {
        }
    }
}
