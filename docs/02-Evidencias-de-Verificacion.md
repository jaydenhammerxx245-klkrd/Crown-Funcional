# Práctica de refactorización — Evidencias de verificación

**Sistema de Gestión de Reservas de Hoteles (Hotel Crown)**
Rama: `refactor/capa-api-y-desacoplamiento` · Entorno: .NET SDK 10.0.401, Windows (sin SQL Server instalado)

Los archivos de salida completos están en `docs/evidencias/`.

---

## 1. Compilación

```
dotnet build "Gestion del Hotel Crown.slnx" --no-incremental
```

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

(Salida completa: `docs/evidencias/compilacion.txt`.)

## 2. Pruebas

```
dotnet test "Gestion del Hotel Crown.slnx"
```

```
Passed!  - Failed: 0, Passed: 52, Skipped: 0, Total: 52 - HotelManagement.Tests.dll
Passed!  - Failed: 0, Passed: 16, Skipped: 0, Total: 16 - HotelManagement.IntegrationTests.dll
```

**68 pruebas, 0 fallos.** Lista completa con el nombre de cada prueba: `docs/evidencias/pruebas.txt`.

### 2.1 Pruebas sin base de datos (`HotelManagement.Tests`, 52)

| Clase | Pruebas | Qué demuestra |
|---|---|---|
| `ReglasReservaTests` | 18 | Flujo de reservas de `ReservaBL` con repositorios en memoria: reserva **exitosa** con total calculado (3 noches × 80 = 240); **rechazos** por fechas invertidas o iguales, fechas faltantes, cliente o habitación inexistente, habitación no disponible, precio inválido y **solapamiento**; caso límite permitido (entrar el día que otro sale); actualizar sin chocar consigo misma, chocando con **otra** reserva, cambiando de habitación (recalcula el total) o con la habitación ya no disponible; listar, obtener y eliminar. |
| `ReservaDominioTests` | 12 | Reglas de la entidad `Reserva` por sí sola: `Noches`, `SeSolapaCon` (7 casos), `ValidarDatos` y `CalcularTotal`. |
| `ValidacionEntidadesTests` | 9 | Validaciones declaradas en las entidades: campos obligatorios, correo, capacidad, precio, piso, salario, clave. |
| `ServiciosCrudTests` | 4 | `ClienteBL` y `HabitacionBL`: CRUD y la regla que impide borrar con reservas. |
| `ArquitecturaTests` | 7 | BL y Entities no referencian la DAL, EF ni SqlClient (en los ensamblados **y** en los `.csproj`), y ningún controlador usa la base de datos directamente. |
| `TipoHabitacionTests` | 1 | Catálogo de tipos de habitación: valores válidos y conversión al guardar. |
| `DashboardBLTests` | 1 | Indicadores del panel de inicio calculados a partir de los repositorios. |

### 2.2 Pruebas de integración (`HotelManagement.IntegrationTests`, 16)

| Clase | Pruebas | Qué demuestra |
|---|---|---|
| `CompatibilidadEsquemaTests` | 2 | **Compatibilidad del esquema** (ver §5). |
| `FlujoReservaConBaseDeDatosTests` | 3 | Crear, rechazar, actualizar y eliminar reservas con los repositorios reales (EF) sobre SQLite. |
| `ApiHttpTests` | 11 | La API completa levantada en memoria: 201 con total calculado, 422 con el motivo (3 reglas), 400 por datos faltantes y precio negativo, 404, 400 por id distinto, 409 al borrar un cliente con reservas, CRUD completo y que `UsuarioApi` nunca devuelve la clave. |

### 2.3 Calidad de las pruebas

- **Cobertura** de las clases con reglas de negocio, medida con el recolector de Microsoft (`dotnet test --collect "Code Coverage"`): `Reserva`, `ReservaBL`, `ClienteBL` y `HabitacionBL` tienen **100 % de líneas y 100 % de ramas** cubiertas.
- **Prueba de mutación manual:** se introdujeron a propósito 4 errores en las reglas, uno por vez, y se ejecutaron las pruebas. Las pruebas detectaron los **4** (luego se restauró el código):

| Error introducido | Pruebas que fallaron |
|---|---|
| Solapamiento con `<=` (impide entrar el día que otro sale) | 2 |
| Se omite la comprobación de disponibilidad | 2 |
| Total sin multiplicar por las noches | 6 |
| Se acepta salida igual a entrada | 1 |

---

## 3. Operación de reserva exitosa y rechazada

### 3.1 En la API (aplicación en ejecución)

Las capturas siguientes son la **salida cruda** de la aplicación en ejecución (Kestrel en `http://localhost:5290`), guardadas en `docs/evidencias/`. Datos: cliente 1 (Alisson García); habitación 101 creada por API para la demostración (80 por noche, disponible); habitación 1502 no disponible.

**Reserva exitosa**

```http
POST /api/ReservaApi
{"idCliente":1,"idHabitacion":41,"fechaEntrada":"2027-02-10","fechaSalida":"2027-02-13"}
```
```
HTTP/1.1 201 Created
{"idReserva":5,"idCliente":1,"idHabitacion":41,"fechaEntrada":"2027-02-10T00:00:00",
 "fechaSalida":"2027-02-13T00:00:00","total":240.0,"huesped":null,
 "atendidoPor":null,"noches":3}
```

El cliente **no envía `total`**: el sistema calcula 3 noches × 80 = 240. (Salida completa: `docs/evidencias/api-reserva-exitosa.txt`.)

**Reserva rechazada por regla de negocio (solapamiento)** — se repite la misma petición:

```http
POST /api/ReservaApi
{"idCliente":1,"idHabitacion":41,"fechaEntrada":"2027-02-10","fechaSalida":"2027-02-13"}
```
```
HTTP/1.1 422 Unprocessable Entity
{"title":"Regla de negocio violada","status":422,
 "detail":"La habitación 101 ya está reservada en esas fechas."}
```

(Salida completa: `docs/evidencias/api-reserva-rechazada.txt`.)

**Otra reserva rechazada (fechas invertidas)**

```http
POST /api/ReservaApi
{"idCliente":1,"idHabitacion":41,"fechaEntrada":"2027-03-10","fechaSalida":"2027-03-08"}
```
```
HTTP/1.1 422 Unprocessable Entity
{"title":"Regla de negocio violada","status":422,
 "detail":"La fecha de salida debe ser posterior a la fecha de entrada."}
```

(Salida completa: `docs/evidencias/api-reserva-rechazada-fechas.txt`.)

Otros rechazos capturados en la misma ejecución:

| Petición | Código | Motivo devuelto |
|---|---|---|
| Habitación 1502 (no disponible) | 422 | “La habitación 1502 no está disponible.” |
| Cliente 99 (no existe) | 422 | “El cliente 99 no existe.” |
| `DELETE /api/ClienteApi/1` (tiene reservas) | 409 | “No se puede eliminar al cliente Alisson García: tiene 3 reserva(s).” |
| `POST /api/HabitacionApi` con `precioNoche: -80` | 400 | “El precio por noche debe ser mayor que cero.” |
| `GET /api/ReservaApi/999` | 404 | Not Found |

(Salida cruda de estas llamadas: `docs/evidencias/api-reglas-reserva.txt`; la batería histórica de 55 llamadas está en `docs/evidencias/api-endpoints.txt`.)

### 3.2 En la interfaz web (MVC)

Al crear desde **Reservas → Nueva Reserva** con la habitación 102, el formulario no se guarda y muestra el motivo:

![Reserva rechazada en la interfaz web](evidencias/capturas/web-reserva-rechazada.png)

La reserva válida sí queda registrada, con el total calculado por el sistema (luego se cambió la salida al 06/12 y el total se recalculó a 400):

![Listado de reservas](evidencias/capturas/web-reservas-lista.png)

---

## 4. Cómo se verificó que las reglas se prueban sin base de datos

1. **Por referencias de proyecto.** `HotelManagement.Tests.csproj` solo referencia `HotelManagement.BL` y `HotelManagement.Entities`. No referencia la DAL ni ningún paquete de Entity Framework, así que **no puede** abrir una base de datos (ver `docs/evidencias/dependencias-proyectos.txt`).
2. **Por sustitución.** Las pruebas crean `ReservaBL`, `ClienteBL` y `HabitacionBL` con repositorios falsos en memoria (`Fakes/RepositoriosEnMemoria.cs`) que implementan las interfaces `IReservaRepositorio`, `IHabitacionRepositorio` e `IClienteRepositorio`. Esto solo es posible porque esas interfaces ahora pertenecen al negocio.
3. **Por prueba automática de arquitectura.** `ArquitecturaTests` falla si BL, Entities o la capa API referencian `HotelManagement.DAL`, `Microsoft.EntityFrameworkCore*` o `Microsoft.Data.SqlClient`, tanto en el ensamblado compilado como en el archivo `.csproj`. Tampoco permite que los controladores usen `HotelDbContext` directamente.
4. **Por entorno.** Las 52 pruebas terminan en unos 0,1–0,2 s en un equipo que **no tiene SQL Server instalado**.

Comparación de dependencias:

```
ANTES   HotelManagement.BL  -> HotelManagement.DAL, HotelManagement.Entities
DESPUÉS HotelManagement.BL  -> HotelManagement.Entities
        HotelManagement.DAL -> HotelManagement.BL, HotelManagement.Entities, EF Core
        HotelManagement.API -> HotelManagement.BL, HotelManagement.Entities, Swagger
        HotelApp.W          -> HotelManagement.API, BL, DAL, Entities
```

Esa es exactamente la regla de una arquitectura orientada al dominio: el núcleo (entidades + casos de uso + puertos) no conoce la persistencia, y el adaptador (EF Core) depende de él. La prueba automática impide que la flecha se invierta de nuevo.

---

## 5. Cómo se verificó la compatibilidad con el esquema actual

1. **Línea base.** El código original del equipo (`678d01a`) no podía generar un esquema: EF no encontraba las claves primarias (`IdCliente`, `IdReserva`…) y fallaba al construir el modelo. El primer commit de esta rama (`38879c9`) solo declaró esas claves y la precisión de los decimales (`decimal(18,2)`, que es además el valor por defecto de SQL Server), **sin cambiar tablas ni columnas**. Desde ese commit se generó, con `HotelDbContext.Database.GenerateCreateScript()` y el proveedor SQL Server, el script `CREATE TABLE` completo, guardado en `HotelManagement.IntegrationTests/Esquema/EsquemaSqlServer_AntesDelRefactor.sql`.
2. **Comparación automática.** `EsquemaSqlServer_EsIdenticoAlDeAntesDelRefactor` genera el mismo script con el código actual y exige que sea **idéntico línea por línea** al de la línea base, quitando únicamente las adiciones posteriores al refactor: las columnas opcionales `Huesped` y `AtendidoPor` de `Reservas` y la tabla independiente `TipoHabitacion`. Ninguna tabla o columna original se renombró, eliminó o cambió de tipo. La prueba pasa.
3. **La prueba sí detecta cambios.** Se cambió temporalmente `ToTable("Reservas")` por `ToTable("Reserva")`: las dos pruebas de esquema fallaron (`Failed: 2`). Se revirtió el cambio.
4. **Columnas originales verificadas una a una.** `TablaReservas_ConservaSusColumnas` comprueba que `IdReserva`, `IdCliente`, `IdHabitacion`, `FechaEntrada`, `FechaSalida` y `Total` siguen existiendo con el mismo tipo; que las dos columnas nuevas son `NULL` (compatibles con filas existentes) y que las reglas de dominio (`Noches`, `SeSolapaCon`…) no generan columnas.
5. **Base de datos ya creada.** `HotelDbContext.AsegurarColumnasReserva()` agrega `Huesped` y `AtendidoPor` a una base existente con `ALTER TABLE`, sin recrearla ni borrar datos (SQLite y SQL Server).
6. **Flujo con repositorios reales.** `FlujoReservaConBaseDeDatosTests` y `ApiHttpTests` crean las tablas con ese mismo modelo en SQLite y ejecutan el flujo completo.
7. **Alcance.** La comparación se hace sobre el script SQL Server que EF genera a partir del modelo; no se ejecutó contra un servidor SQL Server real porque el equipo de pruebas no lo tiene. Como EF usa ese mismo modelo para leer y escribir, un script idéntico en lo original garantiza que las consultas siguen apuntando a las mismas tablas y columnas.

Tabla de reservas (las dos últimas columnas son adiciones posteriores, opcionales):

```sql
CREATE TABLE [Reservas] (
    [IdReserva] int NOT NULL IDENTITY,
    [IdCliente] int NOT NULL,
    [IdHabitacion] int NOT NULL,
    [FechaEntrada] datetime2 NOT NULL,
    [FechaSalida] datetime2 NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Huesped] nvarchar(120) NULL,
    [AtendidoPor] nvarchar(120) NULL,
    CONSTRAINT [PK_Reservas] PRIMARY KEY ([IdReserva])
);
```

Las nuevas propiedades de dominio (`Noches`) son de solo lectura y no generan columnas.

---

## 6. Cómo reproducir

```bash
git checkout refactor/capa-api-y-desacoplamiento
dotnet build "Gestion del Hotel Crown.slnx"
dotnet test  "Gestion del Hotel Crown.slnx"
cd HotelApp.W && dotnet run --launch-profile http   # http://localhost:5290/swagger
powershell -ExecutionPolicy Bypass -File ..\docs\demo-api.ps1   # 55 llamadas a la API
```

En desarrollo la aplicación usa SQLite (`Crown.db`); en producción, SQL Server con `DefaultConnection` (configurable con `"DatabaseProvider"` en `appsettings*.json`).
