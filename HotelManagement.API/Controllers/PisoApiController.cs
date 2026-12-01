using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>API REST de pisos.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class PisoApiController : ApiCrudControllerBase<Piso, Piso>
    {
        public PisoApiController(IPisoBL pisoBL)
            : base(new CrudApiDelegados<Piso, Piso>(
                pisoBL.ObtenerTodosAsync,
                pisoBL.ObtenerPorIdAsync,
                p => pisoBL.CrearAsync(p),
                p => pisoBL.ActualizarAsync(p),
                pisoBL.EliminarAsync,
                p => p.IdPiso,
                p => p.IdPiso = 0))
        {
        }
    }
}
