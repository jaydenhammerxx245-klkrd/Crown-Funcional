using HotelManagement.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.IntegrationTests
{
    /// <summary>
    /// Demuestra que el refactor NO cambió el esquema de base de datos original.
    /// Genera el script CREATE TABLE de SQL Server a partir del modelo actual (sin conectarse a ningún
    /// servidor) y lo compara con la instantánea generada desde el código anterior al refactor.
    /// </summary>
    public class CompatibilidadEsquemaTests
    {
        private static string GenerarEsquemaSqlServerActual()
        {
            var opciones = new DbContextOptionsBuilder<HotelDbContext>()
                .UseSqlServer("Server=.;Database=Crown") // no se abre la conexión
                .Options;

            using var contexto = new HotelDbContext(opciones);
            return contexto.Database.GenerateCreateScript();
        }

        private static string Normalizar(string sql) => string.Join("\n",
            sql.Replace("\r\n", "\n").Split('\n')
                .Select(linea => linea.TrimEnd())
                .Where(linea => linea.Length > 0));

        /// <summary>
        /// Quita las adiciones posteriores al refactor: las dos columnas opcionales de Reserva
        /// (Huesped, AtendidoPor) y la tabla independiente TipoHabitacion. Son aditivas: no
        /// renombran, eliminan ni cambian el tipo de ninguna tabla o columna original.
        /// </summary>
        private static string QuitarAdicionesPosteriores(string sql)
        {
            var resultado = new List<string>();
            var dentroDeTablaAditiva = false;

            foreach (var linea in sql.Replace("\r\n", "\n").Split('\n'))
            {
                if (linea.StartsWith("CREATE TABLE [TipoHabitacion]"))
                {
                    dentroDeTablaAditiva = true;
                    continue;
                }

                if (dentroDeTablaAditiva)
                {
                    if (linea.Trim() == "GO")
                        dentroDeTablaAditiva = false;
                    continue;
                }

                if (linea.Contains("[Huesped]") || linea.Contains("[AtendidoPor]"))
                    continue;

                resultado.Add(linea);
            }

            return string.Join("\n", resultado);
        }

        [Fact]
        public void EsquemaSqlServer_EsIdenticoAlDeAntesDelRefactor()
        {
            var antes = Normalizar(File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "Esquema", "EsquemaSqlServer_AntesDelRefactor.sql")));

            var actualSinAdicionesPosteriores = Normalizar(
                QuitarAdicionesPosteriores(GenerarEsquemaSqlServerActual()));

            Assert.Equal(antes, actualSinAdicionesPosteriores);
        }

        [Fact]
        public void TablaReservas_ConservaSusColumnas()
        {
            var esquema = GenerarEsquemaSqlServerActual();

            // Columnas originales: mismo nombre y tipo.
            Assert.Contains("CREATE TABLE [Reservas] (", esquema);
            Assert.Contains("[IdReserva] int NOT NULL IDENTITY", esquema);
            Assert.Contains("[IdCliente] int NOT NULL", esquema);
            Assert.Contains("[IdHabitacion] int NOT NULL", esquema);
            Assert.Contains("[FechaEntrada] datetime2 NOT NULL", esquema);
            Assert.Contains("[FechaSalida] datetime2 NOT NULL", esquema);
            Assert.Contains("[Total] decimal(18,2) NOT NULL", esquema);

            // Adiciones posteriores: opcionales, no rompen filas existentes.
            Assert.Contains("[Huesped] nvarchar(120) NULL", esquema);
            Assert.Contains("[AtendidoPor] nvarchar(120) NULL", esquema);

            // Las reglas nuevas del dominio (Noches, SeSolapaCon...) no agregan columnas.
            Assert.DoesNotContain("[Noches]", esquema);
        }
    }
}
