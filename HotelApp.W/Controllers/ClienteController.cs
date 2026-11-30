using HotelManagement.BL.Interfaces;
using HotelManagement.Entities;

namespace HotelApp.W.Controllers
{
    public sealed class ClienteController : CrudControllerBase<Cliente>
    {
        public ClienteController(IClienteBL clienteBL)
            : base(new CrudMvcDelegados<Cliente>(
                clienteBL.GetAllAsync,
                clienteBL.GetByIdAsync,
                c => clienteBL.AddAsync(c),
                c => clienteBL.UpdateAsync(c),
                clienteBL.DeleteAsync,
                c => $"al cliente {c.Nombre} {c.Apellido}"))
        {
        }

        protected override bool NotFoundSiActualizarFalla => true;
        protected override bool TempDataErrorAlEliminar => true;
    }
}
