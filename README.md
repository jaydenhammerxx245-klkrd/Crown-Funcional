# Hotel Crown — Sistema de Gestión de Reservas de Hoteles

Aplicación ASP.NET Core (.NET 10) con arquitectura por capas: web MVC + API REST, lógica de negocio, acceso a datos con Entity Framework Core y dominio.

La solución está organizada como una **arquitectura orientada al dominio (cebolla)**: el modelo y las reglas del negocio viven en `HotelManagement.Entities`, los casos de uso y los contratos en `HotelManagement.BL`, la persistencia con EF Core es un adaptador en `HotelManagement.DAL`, la API REST y Swagger forman su propia capa en `HotelManagement.API` y `HotelApp.W` compone todo. Las dependencias apuntan hacia el dominio.

## Arquitectura

![Arquitectura cebolla](https://raw.githubusercontent.com/jaydenhammerxx245-klkrd/Crown-Funcional/main/docs/evidencias/capturas/arquitectura-cebolla.svg)

Detalle y diagrama Mermaid en [04-Arquitectura-Cebolla.md](docs/04-Arquitectura-Cebolla.md).

## Entregas

| Entrega | Documento |
|---|---|
| Práctica de refactorización — Diagnóstico y propuesta | [PDF](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/01-Diagnostico-y-Propuesta.pdf) · [Markdown](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/01-Diagnostico-y-Propuesta.md) |
| Práctica de refactorización — Evidencias de verificación | [PDF](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/02-Evidencias-de-Verificacion.pdf) · [Markdown](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/02-Evidencias-de-Verificacion.md) |
| Desarrollo de la capa de API | [PDF](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/03-Capa-de-API.pdf) · [Markdown](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/03-Capa-de-API.md) |
| Arquitectura cebolla | [PDF](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/04-Arquitectura-Cebolla.pdf) · [Markdown](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/blob/main/docs/04-Arquitectura-Cebolla.md) |
| Salidas de compilación, pruebas y llamadas a la API | [docs/evidencias](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/tree/main/docs/evidencias) |
| Descargar todo el proyecto | [ZIP de la rama main](https://github.com/jaydenhammerxx245-klkrd/Crown-Funcional/archive/refs/heads/main.zip) |

Enlaces directos de descarga (sin visor):

- https://raw.githubusercontent.com/jaydenhammerxx245-klkrd/Crown-Funcional/main/docs/01-Diagnostico-y-Propuesta.pdf
- https://raw.githubusercontent.com/jaydenhammerxx245-klkrd/Crown-Funcional/main/docs/02-Evidencias-de-Verificacion.pdf
- https://raw.githubusercontent.com/jaydenhammerxx245-klkrd/Crown-Funcional/main/docs/03-Capa-de-API.pdf
- https://raw.githubusercontent.com/jaydenhammerxx245-klkrd/Crown-Funcional/main/docs/04-Arquitectura-Cebolla.pdf

## Interfaz

Panel de inicio con indicadores, próximas reservas, instalaciones del hotel y acceso a cada módulo. Cada sección (Reservas, Habitaciones, Clientes, Pisos, Edificios, Empleados, Usuarios) tiene listado, detalle, alta, edición y baja; el formulario de reserva usa listas de clientes y habitaciones y muestra el motivo cuando una regla de negocio la rechaza.

![Panel de inicio](https://raw.githubusercontent.com/jaydenhammerxx245-klkrd/Crown-Funcional/main/docs/evidencias/capturas/web-inicio.jpg)

Las imágenes del hotel están en `HotelApp.W/wwwroot/Imagenes/Hotel/`; la interfaz usa copias optimizadas para web en la subcarpeta `web/`.

## Estructura

| Proyecto | Responsabilidad | Depende de |
|---|---|---|
| `HotelManagement.Entities` | Dominio: entidades y reglas propias de la reserva | — |
| `HotelManagement.BL` | Servicios de negocio y contratos de repositorio (`Repositorios/`) | Entities |
| `HotelManagement.API` | Controladores REST (`Controllers/`) y Swagger (`Swagger/`); registra la capa con `AddHotelApi()` / `AddHotelSwagger()` | BL, Entities |
| `HotelManagement.DAL` | `HotelDbContext` y repositorios EF que implementan los contratos | BL, Entities, EF Core |
| `HotelApp.W` | Web MVC (`Controllers/`, `Views/`) y composición de dependencias | API, BL, DAL, Entities |
| `HotelManagement.Tests` | Pruebas de reglas de negocio **sin base de datos** | BL, Entities |
| `HotelManagement.IntegrationTests` | Compatibilidad del esquema y flujo con repositorios reales | DAL, BL, Entities |

## Ejecutar

Requisito: .NET SDK 10.

```bash
dotnet build "Gestion del Hotel Crown.slnx"
dotnet test  "Gestion del Hotel Crown.slnx"

cd HotelApp.W
dotnet run --launch-profile http
```
