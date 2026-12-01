# Arquitectura cebolla — Hotel Crown

La solución sigue una **arquitectura orientada al dominio**. Las dependencias apuntan hacia el centro: el dominio no conoce a ninguna otra capa.

> Versión gráfica en círculos concéntricos: [`arquitectura-cebolla.svg`](evidencias/capturas/arquitectura-cebolla.svg)

## Anillos

```mermaid
flowchart TB
    subgraph ENTREGA["Anillo 4 · Adaptadores de entrega"]
        direction LR
        WEB["HotelApp.W<br/>MVC + composición"]
        API["HotelManagement.API<br/>REST + Swagger"]
    end

    subgraph INFRA["Anillo 3 · Infraestructura"]
        DAL["HotelManagement.DAL<br/>EF Core"]
    end

    subgraph APLIC["Anillo 2 · Aplicación"]
        BL["HotelManagement.BL<br/>casos de uso + contratos"]
    end

    subgraph DOM["Anillo 1 · Dominio"]
        ENT["HotelManagement.Entities<br/>entidades y reglas de reserva"]
    end

    WEB --> BL
    API --> BL
    WEB -. "registra" .-> API
    WEB -. "composition root" .-> DAL
    DAL -. "implementa contratos" .-> BL
    BL --> ENT
```

## Capas y proyectos

| Anillo | Proyecto | Responsabilidad | Depende de |
|---|---|---|---|
| 4 · Entrega | `HotelApp.W` | MVC, vistas y composición de dependencias | API, BL, DAL, Entities |
| 4 · Entrega | `HotelManagement.API` | Controladores REST, reglas HTTP y Swagger | BL, Entities |
| 3 · Infraestructura | `HotelManagement.DAL` | `HotelDbContext` y repositorios EF | BL, Entities, EF Core |
| 2 · Aplicación | `HotelManagement.BL` | Servicios de negocio y puertos de repositorio | Entities |
| 1 · Dominio | `HotelManagement.Entities` | Entidades y reglas de la reserva | — |

## Regla de oro

- `Entities` no referencia a nadie.
- `BL` solo referencia a `Entities` y define los contratos que debe cumplir la persistencia.
- `DAL` implementa esos contratos con Entity Framework Core.
- `API` expone los casos de uso de `BL` como HTTP y contiene toda la configuración de Swagger.
- `HotelApp.W` es el único ejecutable: crea el host, registra BL + DAL + API y decide qué base de datos usar.

## Consecuencia de la separación

La carpeta `Api/` ya no está dentro de `HotelApp.W`. Los controladores y los filtros de Swagger viven en `HotelManagement.API`, que se registra en el host con tres métodos:

```csharp
builder.Services.AddControllersWithViews().AddHotelApi();
builder.Services.AddHotelSwagger();
app.UseHotelSwagger();
```

La URL no cambia: Swagger sigue en `http://localhost:5290/swagger` y los endpoints en `/api/{Entidad}Api`.
