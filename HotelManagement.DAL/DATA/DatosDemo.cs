using HotelManagement.DAL.Context;
using HotelManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.DAL.Seeding
{
    public static class DatosDemo
    {
        private static readonly string[] Bloques =
        [
            "Bloque A",
            "Bloque B",
            "Bloque C",
            "Bloque D",
        ];

        // Nombres usados por la semilla anterior; se renombran para no perder los pisos
        // ni las habitaciones ya creados en una base de datos de desarrollo existente.
        private static readonly string[] BloquesAnteriores =
        [
            "Hotel Crown",
            "Hotel Paradise",
            "Hotel Caribe",
            "Hotel Luxury",
        ];

        private const int PisosPorBloque = 5;
        private const int HabitacionesPorPiso = 40;

        private const decimal PrecioSimple = 300m;
        private const decimal PrecioDoble = 350m;
        private const decimal PrecioSuite = 450m;
        private const decimal PrecioPremium = 500m;

        private static readonly (string Nombre, string Descripcion)[] Tipos =
        [
            (TiposHabitacion.Simple, "1 huésped · tarifa accesible"),
            (TiposHabitacion.Doble, "2 huéspedes"),
            (TiposHabitacion.Suite, "2 adultos + 1 menor"),
            (TiposHabitacion.Premium, "2-3 huéspedes · tarifa superior"),
        ];

        public static void Sembrar(HotelDbContext context)
        {
            using (context.Database.BeginTransaction())
            {
                SembrarTipos(context);

                var bloques = AsegurarBloques(context);
                AsegurarPisosYHabitaciones(context, bloques);
                SembrarClientes(context);
                SembrarEmpleados(context);
                SembrarReservas(context);

                context.SaveChanges();
                context.Database.CurrentTransaction!.Commit();
            }
        }

        private static List<Build> AsegurarBloques(HotelDbContext context)
        {
            var existentes = context.Builds.OrderBy(b => b.IdBuild).ToList();
            var bloques = new List<Build>(Bloques.Length);

            for (var i = 0; i < Bloques.Length; i++)
            {
                var nombre = Bloques[i];
                var bloque = existentes.FirstOrDefault(b =>
                    b.Nombre == nombre || b.Nombre == BloquesAnteriores[i]);

                if (bloque is null)
                {
                    bloque = new Build { Nombre = nombre, Descripcion = string.Empty };
                    context.Builds.Add(bloque);
                }

                bloque.Nombre = nombre;
                bloque.Descripcion =
                    $"Disponible · {PisosPorBloque} pisos · {HabitacionesPorPiso} habitaciones por piso · Simple, Doble, Suite y Premium";
                bloque.CantidadPisos = PisosPorBloque;
                bloques.Add(bloque);
            }

            context.SaveChanges();
            return bloques;
        }

        private static void AsegurarPisosYHabitaciones(HotelDbContext context, IReadOnlyList<Build> bloques)
        {
            for (var i = 0; i < bloques.Count; i++)
            {
                var bloque = bloques[i];

                for (var pisoNumero = 1; pisoNumero <= PisosPorBloque; pisoNumero++)
                {
                    var piso = context.Pisos.FirstOrDefault(p =>
                        p.IdBuild == bloque.IdBuild && p.NumeroPiso == pisoNumero);

                    if (piso is null)
                    {
                        piso = new Piso
                        {
                            IdBuild = bloque.IdBuild,
                            NumeroPiso = pisoNumero,
                            Nombre = $"{bloque.Nombre} - Piso {pisoNumero}",
                        };
                        context.Pisos.Add(piso);
                        context.SaveChanges();
                    }

                    var prefijo = (i + 1) * 1000 + pisoNumero * 100;

                    for (var numero = 1; numero <= HabitacionesPorPiso; numero++)
                    {
                        var numeroHabitacion = $"{prefijo + numero}";
                        var habitacion = context.Habitaciones.FirstOrDefault(h =>
                            h.IdPiso == piso.IdPiso && h.Numero == numeroHabitacion);

                        if (habitacion is null)
                        {
                            habitacion = new Habitacion { Numero = numeroHabitacion };
                            context.Habitaciones.Add(habitacion);
                        }

                        var (capacidad, precio, tipo) = numero switch
                        {
                            <= 24 => (2, PrecioSimple, TipoHabitacionValor.Simple),
                            <= 32 => (2, PrecioDoble, TipoHabitacionValor.Doble),
                            <= 37 => (3, PrecioSuite, TipoHabitacionValor.Suite),
                            _ => (3, PrecioPremium, TipoHabitacionValor.Premium),
                        };

                        habitacion.IdPiso = piso.IdPiso;
                        habitacion.Capacidad = capacidad;
                        habitacion.PrecioNoche = precio;
                        habitacion.Precio = precio;
                        habitacion.Tipo = tipo;
                        habitacion.Estado = EstadoHabitacion.Disponible;
                        habitacion.Disponible = true;
                    }
                }
            }
        }

        private static void SembrarClientes(HotelDbContext context)
        {
            var huespedes = new[]
            {
                new Cliente
                {
                    Nombre = "Alisson",
                    Apellido = "García",
                    Cedula = "001-1111111-1",
                    Telefono = "809-555-0301",
                    Correo = "alisson@correo.com",
                },
                new Cliente
                {
                    Nombre = "Carla",
                    Apellido = "Ruiz",
                    Cedula = "001-2222222-2",
                    Telefono = "809-555-0302",
                    Correo = "carla@correo.com",
                },
                new Cliente
                {
                    Nombre = "Camila",
                    Apellido = "Torres",
                    Cedula = "001-3333333-3",
                    Telefono = "809-555-0303",
                    Correo = "camila@correo.com",
                },
            };

            foreach (var huesped in huespedes)
            {
                if (!context.Clientes.Any(c => c.Nombre == huesped.Nombre))
                    context.Clientes.Add(huesped);
            }

            context.SaveChanges();
        }

        private static void SembrarEmpleados(HotelDbContext context)
        {
            var empleados = new[]
            {
                new Empleado
                {
                    Nombre = "Hugo",
                    Apellido = "García",
                    Cedula = "001-4444444-4",
                    Telefono = "809-555-0401",
                    Cargo = "Gerente general",
                    Salario = 45000m,
                    Correo = "hugo@crown.com",
                },
                new Empleado
                {
                    Nombre = "Paco",
                    Apellido = "Ruiz",
                    Cedula = "001-5555555-5",
                    Telefono = "809-555-0402",
                    Cargo = "Recepcionista",
                    Salario = 28000m,
                    Correo = "paco@crown.com",
                },
                new Empleado
                {
                    Nombre = "Luis",
                    Apellido = "Torres",
                    Cedula = "001-6666666-6",
                    Telefono = "809-555-0403",
                    Cargo = "Administrador",
                    Salario = 35000m,
                    Correo = "luis@crown.com",
                },
            };

            foreach (var empleado in empleados)
            {
                if (!context.Empleados.Any(e => e.Nombre == empleado.Nombre))
                    context.Empleados.Add(empleado);
            }

            context.SaveChanges();
        }

        private static void SembrarReservas(HotelDbContext context)
        {
            var ejemplos = new (string Huesped, string AtendidoPor, string NumeroHabitacion, DateTime Entrada, DateTime Salida)[]
            {
                ("Alisson", "Hugo", "1101", new DateTime(2026, 12, 1), new DateTime(2026, 12, 4)),
                ("Carla", "Paco", "2138", new DateTime(2026, 12, 5), new DateTime(2026, 12, 8)),
                ("Camila", "Luis", "3102", new DateTime(2026, 12, 9), new DateTime(2026, 12, 12)),
            };

            foreach (var (huesped, atendidoPor, numeroHabitacion, entrada, salida) in ejemplos)
            {
                var cliente = context.Clientes.First(c => c.Nombre == huesped);
                var habitacion = context.Habitaciones.First(h => h.Numero == numeroHabitacion);

                if (!context.Reservas.Any(r => r.Huesped == huesped && r.AtendidoPor == atendidoPor))
                {
                    context.Reservas.Add(new Reserva
                    {
                        IdCliente = cliente.IdCliente,
                        IdHabitacion = habitacion.IdHabitacion,
                        FechaEntrada = entrada,
                        FechaSalida = salida,
                        Total = (salida - entrada).Days * habitacion.PrecioNoche,
                        Huesped = huesped,
                        AtendidoPor = atendidoPor,
                    });
                }

                habitacion.Disponible = false;
                habitacion.Estado = EstadoHabitacion.Reservada;
            }

            context.SaveChanges();
        }

        private static void SembrarTipos(HotelDbContext context)
        {
            var conexion = context.Database.GetDbConnection();
            if (conexion.State != System.Data.ConnectionState.Open)
                conexion.Open();

            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText =
                    context.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true
                        ? "CREATE TABLE IF NOT EXISTS TipoHabitacion (IdTipoHabitacion INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, Nombre TEXT NOT NULL, Descripcion TEXT NULL);"
                        : "IF OBJECT_ID(N'dbo.TipoHabitacion', N'U') IS NULL CREATE TABLE dbo.TipoHabitacion (IdTipoHabitacion INT IDENTITY(1,1) NOT NULL PRIMARY KEY, Nombre NVARCHAR(100) NOT NULL, Descripcion NVARCHAR(300) NULL);";
                comando.ExecuteNonQuery();
            }

            if (context.TiposHabitacion.Any())
                return;

            foreach (var (nombre, descripcion) in Tipos)
                context.TiposHabitacion.Add(new TipoHabitacion { Nombre = nombre, Descripcion = descripcion });

            context.SaveChanges();
        }
    }
}
