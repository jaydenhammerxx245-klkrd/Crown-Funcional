using HotelApp.W.Models;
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
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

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


        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .ConfigureApiBehaviorOptions(options =>
            {
                // Respuesta 400 de validación con título en español (el detalle de cada campo viene de las entidades).
                options.InvalidModelStateResponseFactory = contexto =>
                    new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
                        new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(contexto.ModelState)
                        {
                            Title = "Uno o más datos no son válidos.",
                            Status = StatusCodes.Status400BadRequest,
                        });
            });
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Hotel Crown API",
                Version = "v1",
                Description = "API REST del Sistema de Gestión de Reservas de Hoteles."
            });

            // Ejemplos concretos en los esquemas (GET y POST) en lugar de "string"/0.
            options.SchemaFilter<SwaggerExamplesSchemaFilter>();
            // Reserva: tres ejemplos con huésped y persona que atendió.
            options.OperationFilter<SwaggerReservaExamplesOperationFilter>();

            var xml = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
            if (File.Exists(xml))
                options.IncludeXmlComments(xml);
        });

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
        app.UseSwagger();
        app.UseSwaggerUI();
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
