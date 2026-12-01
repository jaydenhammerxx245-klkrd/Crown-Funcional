using System.Text.Json;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HotelManagement.API.Swagger;

/// <summary>
/// Muestra en Swagger UI los tres pares de ejemplo de Reserva (huésped y persona
/// que atendió) tanto en el cuerpo de POST/PUT como en la respuesta del GET.
/// </summary>
public sealed class SwaggerReservaExamplesOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var ruta = context.ApiDescription.RelativePath;
        if (ruta is null || !ruta.Contains("ReservaApi", StringComparison.OrdinalIgnoreCase))
            return;

        var metodo = context.ApiDescription.HttpMethod;
        var esGet = string.Equals(metodo, "GET", StringComparison.OrdinalIgnoreCase);
        var esLista = esGet && !ruta.Contains("{id}", StringComparison.OrdinalIgnoreCase);

        if (!esGet && operation.RequestBody?.Content is not null)
            AplicarEjemplos(operation.RequestBody.Content.Values, comoLista: false);

        if (operation.Responses is not null &&
            operation.Responses.TryGetValue("200", out var respuesta) &&
            respuesta.Content is not null)
            AplicarEjemplos(respuesta.Content.Values, esLista);
    }

    private static void AplicarEjemplos(IEnumerable<IOpenApiMediaType> contenidos, bool comoLista)
    {
        foreach (var contenido in contenidos)
        {
            if (contenido is not Microsoft.OpenApi.OpenApiMediaType concreto) continue;
            concreto.Examples ??= new Dictionary<string, IOpenApiExample>();
            concreto.Examples.Clear();

            foreach (var (clave, huesped, atendidoPor) in Pares)
            {
                object datos = new
                {
                    idReserva = 36,
                    idCliente = 1,
                    idHabitacion = 36,
                    fechaEntrada = "2026-11-25T03:25:14.962Z",
                    fechaSalida = "2026-11-28T12:00:00.000Z",
                    total = 1050.00,
                    huesped,
                    atendidoPor
                };
                var valor = JsonSerializer.SerializeToNode(comoLista ? new[] { datos } : datos);
                concreto.Examples[clave] = new OpenApiExample { Value = valor };
            }
        }
    }

    private static readonly (string Clave, string Huesped, string AtendidoPor)[] Pares =
    [
        ("Hugo - Alisson", "Alisson", "Hugo"),
        ("Paco - Carla", "Carla", "Paco"),
        ("Luis - Camila", "Camila", "Luis"),
    ];
}
