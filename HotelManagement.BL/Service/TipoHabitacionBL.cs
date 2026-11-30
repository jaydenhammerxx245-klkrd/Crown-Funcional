using HotelManagement.BL.Interfaces;
using HotelManagement.BL.Repositorios;
using HotelManagement.Entities;

namespace HotelManagement.BL.Services
{
    public class TipoHabitacionBL : ITipoHabitacionBL
    {
        private readonly ITipoHabitacionRepositorio _repositorio;

        public TipoHabitacionBL(ITipoHabitacionRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public Task<List<TipoHabitacion>> ObtenerTodosAsync() => _repositorio.ObtenerTodosAsync();

        public Task<TipoHabitacion?> ObtenerPorIdAsync(int id) => _repositorio.ObtenerPorIdAsync(id);

        public Task CrearAsync(TipoHabitacion tipo) => _repositorio.AgregarAsync(tipo);

        public Task<bool> ActualizarAsync(TipoHabitacion tipo) =>
            _repositorio.ActualizarAsync(tipo.IdTipoHabitacion, tipo);

        public Task<bool> EliminarAsync(int id) => _repositorio.EliminarAsync(id);
    }
}
