using HotelManagement.BL.Services;
using HotelManagement.Entities;
using HotelManagement.Tests.Fakes;

namespace HotelManagement.Tests
{
    /// <summary>CRUD del catálogo de tipos de habitación, sin base de datos.</summary>
    public class TipoHabitacionTests
    {
        [Fact]
        public async Task TipoHabitacionBL_CrudCompleto()
        {
            var repositorio = new TipoHabitacionRepositorioFalso();
            var servicio = new TipoHabitacionBL(repositorio);

            await servicio.CrearAsync(new TipoHabitacion { Nombre = "Simple", Descripcion = "1 huésped" });
            await servicio.CrearAsync(new TipoHabitacion { Nombre = "Suite", Descripcion = "2 adultos + 1 menor" });

            Assert.Equal(2, (await servicio.ObtenerTodosAsync()).Count);
            Assert.Equal("Suite", (await servicio.ObtenerPorIdAsync(2))!.Nombre);

            Assert.True(await servicio.ActualizarAsync(new TipoHabitacion
            {
                IdTipoHabitacion = 2,
                Nombre = "Suite Premium",
                Descripcion = "2 adultos + 2 menores",
            }));
            Assert.Equal("Suite Premium", (await servicio.ObtenerPorIdAsync(2))!.Nombre);

            Assert.False(await servicio.ActualizarAsync(new TipoHabitacion { IdTipoHabitacion = 99, Nombre = "Inexistente" }));
            Assert.True(await servicio.EliminarAsync(1));
            Assert.False(await servicio.EliminarAsync(99));
            Assert.Null(await servicio.ObtenerPorIdAsync(1));
        }
    }
}
