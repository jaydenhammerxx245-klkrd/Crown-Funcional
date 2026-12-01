using System.Text.Json;
using System.Text.Json.Nodes;
using HotelManagement.Entities;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HotelManagement.API.Swagger;

/// <summary>
/// Examples reales para los esquemas de la API. Swashbuckle, por defecto, muestra
/// "string" y 0; aquí se muestran valores representativos de Hotel Crown.
/// </summary>
public sealed class SwaggerExamplesSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var example = ObtenerEjemplo(context.Type);
        var nodo = example is null ? null : JsonSerializer.SerializeToNode(example);
        if (nodo is null) return;

        // OpenAPI 3.0 usa "example"; el tipo concreto permite asignarlo.
#pragma warning disable CS0618 // Swagger UI 3.0 necesita "example" aunque la API marca la propiedad como obsoleta.
        if (schema is Microsoft.OpenApi.OpenApiSchema concreto)
            concreto.Example = nodo;
#pragma warning restore CS0618

        // Reserva muestra además los tres pares de ejemplo en el documento OpenAPI.
        if (context.Type == typeof(Reserva) && schema.Examples is not null)
        {
            foreach (var (huesped, atendidoPor) in ParesReserva)
            {
                var variante = JsonSerializer.SerializeToNode(EjemploReserva(huesped, atendidoPor));
                if (variante is not null)
                    schema.Examples.Add(variante);
            }
        }
    }

    private static readonly (string Huesped, string AtendidoPor)[] ParesReserva =
    [
        ("Alisson", "Hugo"),
        ("Carla", "Paco"),
        ("Camila", "Luis"),
    ];

    private static object? ObtenerEjemplo(Type tipo) => tipo switch
    {
        _ when tipo == typeof(Build) => new
        {
            idBuild = 1,
            nombre = "Hotel Crown",
            descripcion = "Bloque principal con 5 pisos",
            cantidadPisos = 5
        },
        _ when tipo == typeof(Cliente) => new
        {
            idCliente = 1,
            nombre = "Ana",
            apellido = "Pérez",
            cedula = "001-1234567-8",
            telefono = "809-555-0101",
            correo = "ana.perez@correo.com"
        },
        _ when tipo == typeof(Empleado) => new
        {
            idEmpleado = 1,
            nombre = "Luis",
            apellido = "Gómez",
            cedula = "002-9876543-2",
            telefono = "809-555-0202",
            cargo = "Recepcionista",
            salario = 25000,
            correo = "luis.gomez@correo.com"
        },
        _ when tipo == typeof(Habitacion) => new
        {
            idHabitacion = 36,
            numero = "1101",
            capacidad = 2,
            precioNoche = 350.00,
            disponible = true,
            idPiso = 1,
            precio = 350.00,
            tipo = "Simple",
            estado = "Disponible"
        },
        _ when tipo == typeof(Piso) => new
        {
            idPiso = 1,
            numeroPiso = 1,
            idBuild = 1,
            nombre = "Piso 1"
        },
        _ when tipo == typeof(Reserva) => EjemploReserva("Alisson", "Hugo"),
        _ when tipo == typeof(TipoHabitacion) => new
        {
            idTipoHabitacion = 1,
            nombre = "Simple",
            descripcion = "1 huésped, tarifa accesible"
        },
        _ when tipo == typeof(Usuario) => new
        {
            idUsuario = 1,
            nombreUsuario = "admin",
            clave = "123456",
            rol = "Admin"
        },
        _ => null
    };

    private static object EjemploReserva(string huesped, string atendidoPor) => new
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
}
