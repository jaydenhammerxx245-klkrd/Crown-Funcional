using HotelManagement.BL.Repositorios;
using HotelManagement.DAL.Context;
using HotelManagement.Entities;

namespace HotelManagement.DAL.Repositories
{
    public class TipoHabitacionRP : RepositorioBase<TipoHabitacion>, ITipoHabitacionRepositorio
    {
        public TipoHabitacionRP(HotelDbContext context) : base(context)
        {
        }
    }
}
