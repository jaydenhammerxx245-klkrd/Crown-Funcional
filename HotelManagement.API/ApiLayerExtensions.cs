using HotelManagement.API.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace HotelManagement.API;

/// <summary>
/// Punto único de entrada de la capa API. El host (HotelApp.W) solo llama a estos
/// métodos de extensión; los controladores y la documentación Swagger viven aquí.
/// </summary>
public static class ApiLayerExtensions
{
    /// <summary>
    /// Registra los controladores REST de esta capa dentro del MVC del host y
    /// traduce las reglas de negocio a respuestas Problem.
    /// </summary>
    public static IMvcBuilder AddHotelApi(this IMvcBuilder mvc)
    {
        mvc.AddApplicationPart(typeof(ApiLayerExtensions).Assembly)
           .ConfigureApiBehaviorOptions(options =>
           {
               options.InvalidModelStateResponseFactory = contexto =>
                   new BadRequestObjectResult(
                       new ValidationProblemDetails(contexto.ModelState)
                       {
                           Title = "Uno o más datos no son válidos.",
                           Status = StatusCodes.Status400BadRequest,
                       });
           });

        return mvc;
    }

    /// <summary>Registra el generador de documentación OpenAPI con los ejemplos de Hotel Crown.</summary>
    public static IServiceCollection AddHotelSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Hotel Crown API",
                Version = "v1",
                Description = "API REST del Sistema de Gestión de Reservas de Hoteles.",
            });

            options.SchemaFilter<SwaggerExamplesSchemaFilter>();
            options.OperationFilter<SwaggerReservaExamplesOperationFilter>();

            var xml = Path.Combine(
                AppContext.BaseDirectory,
                $"{typeof(ApiLayerExtensions).Assembly.GetName().Name}.xml");
            if (File.Exists(xml))
                options.IncludeXmlComments(xml);
        });

        return services;
    }

    /// <summary>Activa el middleware de Swagger en el pipeline del host.</summary>
    public static IApplicationBuilder UseHotelSwagger(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        return app;
    }
}
