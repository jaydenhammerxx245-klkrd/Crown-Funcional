using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>API REST de edificios (Build).</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class BuildApiController : ApiCrudControllerBase<Build, Build>
    {
        public BuildApiController(IBuildBL buildBL)
            : base(new CrudApiDelegados<Build, Build>(
                buildBL.ObtenerTodosAsync,
                buildBL.ObtenerPorIdAsync,
                b => buildBL.CrearAsync(b),
                b => buildBL.ActualizarAsync(b),
                buildBL.EliminarAsync,
                b => b.IdBuild,
                b => b.IdBuild = 0))
        {
        }
    }
}
