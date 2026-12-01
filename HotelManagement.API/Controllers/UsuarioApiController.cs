using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>Datos de un usuario que devuelve la API (nunca incluye la clave).</summary>
    public record UsuarioRespuesta(int IdUsuario, string NombreUsuario, string Rol)
    {
        public static UsuarioRespuesta Desde(Usuario u) => new(u.IdUsuario, u.NombreUsuario, u.Rol);
    }

    /// <summary>API REST de usuarios.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class UsuarioApiController : ApiCrudControllerBase<Usuario, UsuarioRespuesta>
    {
        public UsuarioApiController(IUsuarioBL usuarioBL)
            : base(new CrudApiDelegados<Usuario, UsuarioRespuesta>(
                usuarioBL.ObtenerTodosAsync,
                usuarioBL.ObtenerPorIdAsync,
                u => usuarioBL.CrearAsync(u),
                u => usuarioBL.ActualizarAsync(u),
                usuarioBL.EliminarAsync,
                u => u.IdUsuario,
                u => u.IdUsuario = 0,
                Proyectar: UsuarioRespuesta.Desde))
        {
        }
    }
}
