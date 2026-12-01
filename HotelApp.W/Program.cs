using HotelApp.W.Models;
using HotelManagement.API;
using HotelManagement.BL.Interfaces;
using HotelManagement.BL.Services;
using HotelManagement.DAL.Context;
using HotelManagement.DAL.Seeding;
using HotelManagement.BL.Repositorios;
using HotelManagement.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
 
public partial class Program {
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Login: mismos valores de siempre, ahora configurables sin tocar el comportamiento.
        builder.Services.Configure<AdminCredentialsOptions>(
            builder.Configuration.GetSection(AdminCredentialsOptions.SectionName));

        builder.Services.AddControllersWithViews()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .AddHotelApi();

        var dbProvider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";
        builder.Services.AddDbContext<HotelDbContext>(options =>
        {
            if (dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
                options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnection"));
            else
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        //DAL
        builder.Services.AddScoped<IEmpleadoRepositorio, EmpleadoRP>();
        builder.Services.AddScoped<IPisoRepositorio, PisoRP>();
        builder.Services.AddScoped<IBuildRepositorio, BuildRP>();
        builder.Services.AddScoped<IHabitacionRepositorio, HabitacionRP>();
        builder.Services.AddScoped<IReservaRepositorio, ReservaRP>();
        builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRP>();
        builder.Services.AddScoped<IClienteRepositorio, ClienteRP>();
        builder.Services.AddScoped<ITipoHabitacionRepositorio, TipoHabitacionRP>();

        // BL
        builder.Services.AddScoped<IEmpleadoBL, EmpleadoBL>();
        builder.Services.AddScoped<IPisoBL, PisoBL>();
        builder.Services.AddScoped<IBuildBL, BuildBL>();
        builder.Services.AddScoped<IHabitacionBL, HabitacionBL>();
        builder.Services.AddScoped<IReservaBL, ReservaBL>();
        builder.Services.AddScoped<IUsuarioBL, UsuarioBL>();
        builder.Services.AddScoped<IClienteBL, ClienteBL>();
        builder.Services.AddScoped<ITipoHabitacionBL, TipoHabitacionBL>();
        builder.Services.AddScoped<IDashboardBL, DashboardBL>();


        // La API y Swagger se registran desde su propia capa (HotelManagement.API).
        builder.Services.AddHotelSwagger();

        var app = builder.Build();

        // El proyecto no tiene migraciones: crea la base de datos y sus tablas si no existen.
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
            context.Database.EnsureCreated();
            context.AsegurarColumnasReserva();

            // Los perfiles de launchSettings.json activan SEED_DEMO; las pruebas no lo hacen,
            // así que sus bases temporales siguen empezando vacías.
            if (Environment.GetEnvironmentVariable("SEED_DEMO") == "true")
                DatosDemo.Sembrar(context);
        }


        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
            // En desarrollo la app corre solo por HTTP (perfil "http"); en producción se fuerza HTTPS.
            app.UseHttpsRedirection();
        }
        app.UseRouting();
        app.UseHotelSwagger();
        app.UseAuthorization();
        app.MapStaticAssets();

        app.MapControllers();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}


public partial class Program { }
