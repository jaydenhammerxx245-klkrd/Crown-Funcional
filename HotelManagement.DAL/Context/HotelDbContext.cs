using HotelManagement.DAL.Conversion;
using HotelManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.DAL.Context
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Build> Builds { get; set; }
        public DbSet<Piso> Pisos { get; set; }
        public DbSet<TipoHabitacion> TiposHabitacion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<Empleado>().ToTable("Empleado");
            modelBuilder.Entity<Habitacion>().ToTable("Habitaciones");
            modelBuilder.Entity<Reserva>().ToTable("Reservas");
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Build>().ToTable("Build");
            modelBuilder.Entity<Piso>().ToTable("Piso");
            modelBuilder.Entity<TipoHabitacion>().ToTable("TipoHabitacion");

            // Las propiedades se llaman "IdX" (no "Id" ni "XId"), por lo que EF Core
            // no las detecta como clave primaria por convención: hay que declararlas.
            modelBuilder.Entity<Cliente>().HasKey(c => c.IdCliente);
            modelBuilder.Entity<Empleado>().HasKey(e => e.IdEmpleado);
            modelBuilder.Entity<Habitacion>().HasKey(h => h.IdHabitacion);
            modelBuilder.Entity<Reserva>().HasKey(r => r.IdReserva);
            modelBuilder.Entity<Usuario>().HasKey(u => u.IdUsuario);
            modelBuilder.Entity<Build>().HasKey(b => b.IdBuild);
            modelBuilder.Entity<Piso>().HasKey(p => p.IdPiso);
            modelBuilder.Entity<TipoHabitacion>().HasKey(t => t.IdTipoHabitacion);

            // Precisión explícita para los montos (evita truncamientos en SQL Server).
            modelBuilder.Entity<Empleado>().Property(e => e.Salario).HasPrecision(18, 2);
            modelBuilder.Entity<Habitacion>().Property(h => h.Precio).HasPrecision(18, 2);
            modelBuilder.Entity<Habitacion>().Property(h => h.PrecioNoche).HasPrecision(18, 2);
            modelBuilder.Entity<Reserva>().Property(r => r.Total).HasPrecision(18, 2);

            // Enums guardados como texto: el DDL sigue siendo nvarchar(max) NOT NULL.
            modelBuilder.Entity<Habitacion>()
                .Property(h => h.Tipo)
                .HasConversion(new TipoHabitacionValorConverter());
            modelBuilder.Entity<Habitacion>()
                .Property(h => h.Estado)
                .HasConversion(new EstadoHabitacionConverter());
        }

        /// <summary>
        /// El proyecto no usa migraciones: EnsureCreated solo crea las tablas cuando no existen.
        /// Este método añade las columnas nuevas de Reservas a una base de datos ya creada.
        /// </summary>
        public void AsegurarColumnasReserva()
        {
            var esSqlite = Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;
            var conexion = Database.GetDbConnection();
            if (conexion.State != System.Data.ConnectionState.Open)
                conexion.Open();

            using var comando = conexion.CreateCommand();
            foreach (var nombre in new[] { "Huesped", "AtendidoPor" })
            {
                if (ExisteColumnaReserva(comando, nombre, esSqlite))
                    continue;

                comando.CommandText = esSqlite
                    ? $"ALTER TABLE Reservas ADD COLUMN {nombre} TEXT NULL;"
                    : $"ALTER TABLE dbo.Reservas ADD {nombre} NVARCHAR(120) NULL;";
                comando.ExecuteNonQuery();
            }
        }

        private static bool ExisteColumnaReserva(System.Data.Common.DbCommand comando, string nombre, bool esSqlite)
        {
            if (esSqlite)
            {
                comando.CommandText = "PRAGMA table_info('Reservas');";
                using var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    if (string.Equals(lector["name"]?.ToString(), nombre, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                return false;
            }

            comando.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservas' AND COLUMN_NAME = @nombre;";
            var parametro = comando.CreateParameter();
            parametro.ParameterName = "@nombre";
            parametro.Value = nombre;
            comando.Parameters.Add(parametro);
            var total = Convert.ToInt32(comando.ExecuteScalar());
            comando.Parameters.Clear();
            return total > 0;
        }
    }
}
