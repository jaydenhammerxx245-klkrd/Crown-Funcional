using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>API REST de clientes.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public sealed class ClienteApiController : ApiCrudControllerBase<Cliente, Cliente>
    {
        public ClienteApiController(IClienteBL clienteBL)
            : base(new CrudApiDelegados<Cliente, Cliente>(
                clienteBL.GetAllAsync,
                clienteBL.GetByIdAsync,
                c => clienteBL.AddAsync(c),
                c => clienteBL.UpdateAsync(c),
                clienteBL.DeleteAsync,
                c => c.IdCliente,
                c => c.IdCliente = 0,
                MapearRegla: ex => ProblemasApi.ReglaNegocio(ex, StatusCodes.Status409Conflict)))
        {
        }
    }
}
