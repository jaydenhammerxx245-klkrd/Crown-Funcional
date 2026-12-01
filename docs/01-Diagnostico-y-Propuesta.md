# Práctica de refactorización — Diagnóstico y propuesta

**Sistema de Gestión de Reservas de Hoteles (SGRH) — Hotel Crown**

| Dato | Valor |
|---|---|
| Solución | `Gestion del Hotel Crown.slnx` (.NET 10, ASP.NET Core MVC + API REST) |
| Repositorio de entrega | `github.com/jaydenhammerxx245-klkrd/Crown-Funcional` (rama `main`) |
| Repositorio de trabajo | `github.com/jaydenhammerxx245-klkrd/ghc` (rama `refactor/capa-api-y-desacoplamiento`) |
| Línea base «antes» | commit `678d01a` — *Add project files* (código original del equipo) |
| Primer commit ejecutable | `38879c9` — *Corrige errores de ejecución de la aplicación web* |
| Entorno verificado | .NET SDK 10.0.401 · Windows · sin SQL Server instalado |

---

## 0. Resumen ejecutivo

1. **El problema.** La capa de negocio (`HotelManagement.BL`) **referenciaba el proyecto de datos** (`HotelManagement.DAL`) y usaba contratos que vivían dentro de la DAL (`IReservaDAL`). El negocio, por tanto, dependía de Entity Framework y de SQL Server. Además, la persistencia estaba repartida de tres formas distintas (EF, listas `static` en la DAL y una lista `static` dentro del propio negocio) y no existían reglas de reserva: la API aceptaba una reserva con la salida antes de la entrada y con total negativo.
2. **La causa.** Dependencia invertida: la política de negocio apuntaba al detalle técnico, en lugar de que el detalle técnico implementara un contrato definido por el negocio. Cambiar la forma de guardar una reserva obligaba a tocar y recompilar el negocio y a arrastrar SQL Server a cualquier prueba.
3. **La solución.** Una **arquitectura orientada al dominio** (DDD táctico + puertos y adaptadores): el modelo y las reglas viven en `HotelManagement.Entities`, los casos de uso y los contratos en `HotelManagement.BL` (`IRepositorio<T>`, `IReservaRepositorio`), la persistencia es un adaptador en `HotelManagement.DAL`, la API REST y Swagger se separaron en `HotelManagement.API` y `HotelApp.W` compone las implementaciones. Las reglas de reserva se prueban con repositorios en memoria, **sin base de datos**.
4. **El resultado.** El negocio y el dominio ya no referencian la DAL, EF Core ni SqlClient (lo verifica una prueba automática). El flujo de reservas conserva su comportamiento y el esquema de base de datos original sigue siendo válido: las tablas y columnas existentes no se renombraron ni se eliminaron.
5. **Lo que no se hizo.** No se renombraron los proyectos existentes: se conservan `HotelManagement.Entities`, `HotelManagement.BL`, `HotelManagement.DAL`, `HotelApp.W` y los nombres de las clases (`ReservaBL`, `ReservaRP`, etc.). La única capa nueva es `HotelManagement.API`, creada para separar los controladores REST y Swagger de la web. El cambio es incremental y reconocible para el equipo.

### Cumplimiento de la rúbrica

| Criterio | Puntos | Sección de este documento |
|---|---|---|
| **Diagnóstico**: acoplamiento negocio–persistencia con ejemplos concretos y diagrama de dependencias actuales | 2.5 | §2 (hallazgos 2.2 a–e, diagrama 2.3, tabla de impacto en §1) |
| **Propuesta**: justificación frente a alternativas y dependencias después del cambio | 2.5 | §3 (alternativas A–E), §4.1–4.4 y diagrama 4.4 |
| **Implementación**: resuelve el acoplamiento y permite probar reglas sin base de datos | 3 | §4.2–4.6 (código y pruebas) |
| **Verificación**: compilación, pruebas, reserva aceptada y rechazada, compatibilidad de esquema | 2 | §5 y documento `02-Evidencias-de-Verificacion.md` |

---

## 1. La pregunta del caso y su respuesta

> *Si cambiara la forma en que el sistema guarda las reservas, ¿qué partes del código se verían afectadas y por qué?*

**Antes del refactor** un cambio de persistencia de reservas afectaba a **cuatro capas y seis puntos del código**, no solo al repositorio:

| # | Parte afectada | Por qué se veía afectada | ¿Debería verse afectada? |
|---|---|---|---|
| 1 | `HotelManagement.DAL/Repositories/ReservaRP.cs` | Es la implementación concreta del guardado. | **Sí**: es el detalle que se quiere cambiar. |
| 2 | `HotelManagement.DAL/Interfaces/IReservaDAL.cs` | El contrato del repositorio vivía en la capa de datos; si cambiaba la tecnología, el contrato podía cambiar con ella. | **No**: el contrato lo necesita el negocio y no debería pertenecer al detalle. |
| 3 | `HotelManagement.BL/Service/ReservaBL.cs` | Importaba `HotelManagement.DAL.Interfaces` y recibía `IReservaDAL`; el negocio no compilaba sin la DAL. | **No**: la lógica de negocio es independiente del almacenamiento. |
| 4 | `HotelManagement.BL/HotelManagement.BL.csproj` | Tenía una `ProjectReference` a la DAL y, por transitividad, arrastraba `Microsoft.EntityFrameworkCore.SqlServer`. | **No**: obliga a recompilar y redistribuir el negocio por un cambio de datos. |
| 5 | `HotelApp.W/Program.cs` | Es la raíz de composición: registra `IReservaDAL → ReservaRP` y el `DbContext`. | **Sí**, pero solo para elegir la implementación. |
| 6 | Cualquier prueba del negocio | Al no existir proyecto de pruebas, la primera prueba habría tenido que simular `IReservaDAL` (tipo de la DAL) y arrastrar EF/SQL Server. | **No**: las reglas deberían probarse sin base de datos. |

**Después del refactor** un cambio de persistencia de reservas afecta únicamente a **1 (la nueva implementación del repositorio)** y a **5 (el registro de dependencias)**. El negocio, el dominio, sus contratos y las pruebas no se tocan.

---

## 2. Diagnóstico: cómo se relacionaban dominio y persistencia

### 2.1 Método

Se revisó el código de la línea base `678d01a` (estructura, referencias entre proyectos, repositorios, `HotelDbContext` y las consultas SQL manuales), se compiló la solución y se ejecutó la API en el primer commit que arrancó (`38879c9`) para comprobar el comportamiento real del flujo de reservas. Los fragmentos que se citan a continuación son textuales de ese código.

### 2.2 Hallazgos concretos en el repositorio

#### a) El negocio dependía del proyecto de datos

`HotelManagement.BL/HotelManagement.BL.csproj` (antes):

```xml
<ItemGroup>
  <ProjectReference Include="..\HotelManagement.DAL\HotelManagement.DAL.csproj" />
  <ProjectReference Include="..\HotelManagement.Entities\HotelManagement.Entities.csproj" />
</ItemGroup>
```

`HotelManagement.BL/Service/ReservaBL.cs` (antes):

```csharp
using HotelManagement.DAL.Interfaces;   // el contrato vive en la capa de datos

public class ReservaBL : IReservaBL
{
    private readonly IReservaDAL _reservaDAL;

    public ReservaBL(IReservaDAL reservaDAL) { _reservaDAL = reservaDAL; }

    public async Task CrearAsync(Reserva reserva)
    {
        await _reservaDAL.CrearAsync(reserva);   // sin ninguna validación
    }
}
```

La DAL incluye `Microsoft.EntityFrameworkCore.SqlServer`; por transitividad, **todo proyecto que usara el negocio compilaba contra EF y SQL Server**.

#### b) No existían reglas de negocio de reservas

`ReservaBL` solo reenviaba llamadas al repositorio (el código anterior es completo: no validaba fechas, cliente, habitación, disponibilidad, solapamiento ni total). La consecuencia se comprobó ejecutando la API en `38879c9`:

```http
POST /api/ReservaApi
{"fechaEntrada":"2026-12-05","fechaSalida":"2026-12-01","total":-5}

HTTP/1.1 200 OK
{"mensaje":"Reserva creada correctamente"}
```

Se aceptó una reserva con **salida anterior a la entrada y total negativo**. El sistema no tenía dónde expresar la regla: ni la entidad ni el servicio la conocían.

#### c) La persistencia estaba repartida y mezclada con el negocio

| Entidad | Dónde se «guardaba» en realidad | Problema |
|---|---|---|
| Reserva, Build, Piso, Usuario | Base de datos con EF (`HotelDbContext`) | Correcto, pero el contrato estaba en la DAL |
| Empleado, Habitación | `static List<>` dentro del repositorio (`EmpleadoRP`, `HabitacionRP`) | Se perdían al reiniciar y no usaban el esquema existente |
| Cliente | `static List<Cliente>` **dentro de la capa de negocio** (`ClienteBL`), ignorando el repositorio que recibía | El negocio *era* su propia persistencia |

`HotelManagement.BL/Service/ClienteBL.cs` (antes):

```csharp
public class ClienteBL : IClienteBL
{
    private static readonly List<Cliente> clientes = [];
    private IClienteDAL _ClienteDAL;          // se recibe, pero nunca se usa

    public async Task AddAsync(Cliente cliente)
    {
        cliente.IdCliente = clientes.Count + 1;
        clientes.Add(cliente);                 // el "guardado" ocurre en el negocio
        await Task.CompletedTask;
    }
}
```

Cambiar cómo se guardan los clientes exigía reescribir el negocio. Lo mismo ocurría con empleados y habitaciones, pero en la DAL y con otra estrategia.

#### d) Dos definiciones incompatibles del esquema

En la DAL convivían el mapeo de EF y consultas SQL escritas a mano (`HotelManagement.DAL/DATSQL/`). Describían tablas distintas:

| Concepto | EF (`HotelDbContext`) | SQL manual (`DATSQL/`) |
|---|---|---|
| Tabla de reservas | `Reservas`, con columna `Total` | `Reserva`, sin `Total` |
| Usuario | `NombreUsuario`, `Clave`, `Rol` | `Username`, `PasswordHash`, `Rol` |
| Cliente | `Correo` | `Email` |

Además, `DATSQL/DBConnection.cs` fijaba la cadena de conexión en el código:

```csharp
private readonly string _connectionString =
    @"Server=(localdb)\MSSQLLocalDB; Database=Crown; Trusted_Connection=True;...";
```

Las consultas manuales no se usaban en ninguna parte del sistema, pero mantenían vivo un segundo esquema y una segunda forma de conectar.

#### e) No había proyecto de pruebas y probar una regla exigía SQL Server

La solución original no incluía pruebas. Como el negocio dependía de la DAL, la primera prueba de una regla de reserva habría necesitado:

1. referenciar `HotelManagement.DAL` (y con ella EF Core y SqlClient),
2. construir un `HotelDbContext` con una cadena de SQL Server,
3. tener el servidor disponible y crear el esquema.

Es decir, **no se podía verificar una regla de negocio sin infraestructura de base de datos**.

### 2.3 Diagrama de dependencias ANTES del refactor

```mermaid
flowchart TB
    W["HotelApp.W<br/>(MVC + API)<br/>raíz de composición"]
    BL["HotelManagement.BL<br/>ReservaBL, ClienteBL…"]
    DAL["HotelManagement.DAL<br/>IReservaDAL ← contrato aquí<br/>ReservaRP, HotelDbContext"]
    E["HotelManagement.Entities<br/>Reserva, Cliente…<br/>(sin reglas)"]
    EF[("EF Core + SQL Server")]

    W --> BL
    W --> DAL
    W --> E
    BL -- "ProjectReference" --> DAL
    BL --> E
    DAL --> E
    DAL --> EF
    BL -. "dependencia transitiva" .-> EF

    style DAL fill:#fde2e2,stroke:#c0392b
    style EF fill:#fde2e2,stroke:#c0392b
```

Lectura del diagrama:

- La flecha **BL → DAL** es el defecto: la política de negocio apunta al detalle técnico.
- **BL → EF** (punteada) no es una referencia directa, pero es real: viene incluida por la DAL y obliga a recompilar y a tener EF/SQL Server para usar el negocio.
- `Entities` no contiene reglas: es solo un conjunto de propiedades.

### 2.4 Consecuencias del diagnóstico

| Consecuencia | Efecto en el mantenimiento y las pruebas |
|---|---|
| Cambio de almacenamiento | Obliga a tocar contratos y negocio; se recompila y se vuelve a probar toda la solución. |
| Pruebas unitarias | No se pueden aislar: cualquier prueba arrastra la DAL y su cadena de conexión. |
| Consistencia del guardado | Tres estrategias distintas (EF, listas en DAL, lista en BL); clientes y empleados se pierden al reiniciar. |
| Esquema | Dos definiciones que no coinciden; riesgo de escribir en tablas que no existen. |
| Reglas de negocio | No hay un lugar único donde vivan; la API acepta datos imposibles. |

---

## 3. Alternativas consideradas

| # | Alternativa | Ventajas | Desventajas | Decisión |
|---|---|---|---|---|
| **A** | **Dejarlo igual y usar mocks de `IReservaDAL`** en las pruebas | Cambio mínimo; no se toca producción | El negocio sigue referenciando la DAL y EF; el contrato sigue en la capa de datos; el acoplamiento se oculta en las pruebas, no se resuelve | Descartada |
| **B** | **Proveedor EF InMemory** para las pruebas | No requiere un servidor SQL | Sigue dependiendo de EF; no es «sin base de datos», es *otra* base de datos; su comportamiento difiere de una relacional (claves, transacciones, SQL) | Descartada |
| **C** | **Arquitectura limpia completa** (proyectos Domain / Application / Infrastructure, modelos de persistencia separados y mapeadores) | Separación máxima; permite cambiar de ORM sin tocar el dominio | Duplica modelos y proyectos, renombra lo que el equipo ya conoce y multiplica el cambio para el plazo; `Entities` ya no depende de EF (el mapeo está en el `DbContext` con Fluent API), así que el beneficio extra no es verificable en esta práctica | Descartada por costo/beneficio |
| **D** | **Inversión de dependencias (patrón Repositorio + puertos)**: el negocio define las interfaces; la DAL las implementa; la Web compone | Elimina BL → DAL; reglas probables con repositorios falsos; conserva proyectos, nombres de clases y esquema; cambio incremental | Obliga a que la Web referencie la DAL para registrar implementaciones (es su papel de raíz de composición) | **Elegida** |
| **E** | **Proyecto de contratos aparte** (`HotelManagement.BL.Contracts` con solo las interfaces) | La DAL no vería los servicios de negocio, solo los contratos | Un proyecto más; para el tamaño actual no aporta una separación adicional verificable y puede extraerse después sin tocar el negocio | Descartada por ahora (evolución natural de D) |

### 3.1 Por qué se eligió la alternativa D

1. **Ataca la causa diagnosticada, no el síntoma.** Invierte la flecha BL → DAL sin reestructurar la solución: el negocio define lo que necesita y la DAL lo cumple.
2. **Hace posible la prueba sin base de datos.** El proyecto de pruebas referencia solo `HotelManagement.BL` y `HotelManagement.Entities`; los repositorios falsos implementan interfaces del negocio. Es imposible abrir una conexión desde ahí.
3. **Conserva el comportamiento y el esquema.** No se renombran tablas ni columnas; los repositorios mantienen su nombre (`ReservaRP`, `ClienteRP`…) y su semántica. La compatibilidad se verifica automáticamente (§4.7).
4. **Es incremental y reconocible.** Se conservan los proyectos originales y las interfaces `I*BL`; solo se agrega `HotelManagement.API` como adaptador de entrega. El equipo no tiene que reaprender la solución; solo cambia de dónde salen los contratos de persistencia y dónde viven los controladores REST.
5. **Tiene un límite claro.** Si en el futuro se necesita otro almacenamiento, se agrega una implementación nueva de los contratos y se cambia el registro en `Program.cs`; ni el dominio ni el negocio se enteran.

### 3.2 Enfoque: arquitectura orientada al dominio

La solución elegida aplica la regla central de una arquitectura orientada al dominio: **el modelo y las reglas del negocio ocupan el centro y las dependencias apuntan hacia ellos**; la persistencia y la entrega HTTP son detalles reemplazables en el borde. No se renombran los proyectos existentes: el núcleo pasa a ser `HotelManagement.Entities` + `HotelManagement.BL`, la DAL queda como adaptador de persistencia y `HotelManagement.API` como adaptador de entrega REST.

| Concepto de DDD | Dónde está en el código |
|---|---|
| Lenguaje ubicuo | `Reserva`, `Cliente`, `Habitacion`, `Noches`, `Total`, `Disponible`, `ReglaNegocioException` |
| Modelo de dominio con comportamiento | `HotelManagement.Entities`: `Reserva.Noches`, `ValidarDatos()`, `SeSolapaCon()`, `CalcularTotal()`; validaciones declarativas de las entidades |
| Raíz de agregado | `Reserva`: sus invariantes (fechas, cliente/habitación, total) se protegen en la propia entidad |
| Servicios de aplicación (casos de uso) | `ReservaBL`, `ClienteBL`, `HabitacionBL`, `DashboardBL`…: orquestan el agregado y los puertos |
| Puertos (contratos del núcleo) | `HotelManagement.BL/Repositorios/IRepositorio<T>`, `IReservaRepositorio`, `IClienteRepositorio`… |
| Adaptadores | `HotelManagement.DAL/Repositories/*RP` + `HotelDbContext` (EF Core); controladores MVC en `HotelApp.W`; controladores REST y Swagger en `HotelManagement.API` |
| Raíz de composición | `HotelApp.W/Program.cs`: elige qué adaptador implementa cada puerto |
| Pruebas del núcleo | `HotelManagement.Tests`: adaptadores en memoria, sin EF ni SQL Server |

**Límite del contexto:** hay un solo contexto delimitado (gestión hotelera: hoteles, pisos, habitaciones, clientes, reservas, empleados y usuarios). Dividirlo en varios *bounded contexts* agregaría proyectos y coordinación sin un beneficio verificable para el alcance de esta práctica; la separación relevante —dominio frente a persistencia— sí está resuelta.

**Qué hace que esto sea DDD y no solo «capas»:** las reglas no están en los controladores ni en el SQL, sino en la entidad y en los servicios de aplicación; el dominio no menciona EF Core ni conoce la base de datos; los repositorios son interfaces declaradas por el núcleo; el mapeo relacional (tablas, claves, precisión) vive únicamente en el adaptador (`HotelDbContext` con Fluent API).

**Lo que deliberadamente no se hizo:** no se separaron `Domain` y `Application` en proyectos distintos, ni se introdujeron eventos de dominio, agregados independientes para `Cliente`/`Habitacion` o modelos de persistencia duplicados. Eso corresponde a la alternativa C y su costo no se justifica para este sistema; la estructura actual ya permite verificarlo todo sin base de datos y aísla el cambio de almacenamiento. Sí se separó la entrega HTTP (API + Swagger) de la web MVC, porque era la única capa que aún estaba mezclada con la composición.

---

## 4. Propuesta implementada

### 4.1 Regla de dependencia

> **El negocio y el dominio no conocen la persistencia. La persistencia conoce (implementa) los contratos del negocio.**

En concreto:

- `HotelManagement.Entities` no referencia ningún proyecto.
- `HotelManagement.BL` referencia solo `Entities` y **declara** `IRepositorio<T>` y `IReservaRepositorio`, `IClienteRepositorio`, etc. en `HotelManagement.BL/Repositorios/`.
- `HotelManagement.DAL` referencia `BL` y `Entities`, e **implementa** esos contratos (`RepositorioBase<T>`, `ReservaRP`, `ClienteRP`…).
- `HotelManagement.API` referencia `BL` y `Entities`: expone los casos de uso como endpoints REST y concentra Swagger.
- `HotelApp.W` referencia API, BL, DAL y Entities, y **compone**: decide qué implementación usa cada contrato en `Program.cs`.

### 4.2 Organización resultante

| Proyecto | Contiene | Depende de |
|---|---|---|
| `HotelManagement.Entities` (dominio) | Entidades y reglas propias de la reserva: `Noches`, `ValidarDatos()`, `SeSolapaCon()`, `CalcularTotal()`; `ReglaNegocioException` | — |
| `HotelManagement.BL` (núcleo: aplicación + puertos) | Servicios `*BL` (casos de uso) y **contratos de persistencia** `IRepositorio<T>`, `IReservaRepositorio`… (`Repositorios/`) | `Entities` |
| `HotelManagement.DAL` (adaptador de persistencia) | `HotelDbContext`, `RepositorioBase<T>` (EF) y `ReservaRP`, `ClienteRP`… que **implementan** los contratos de BL | `BL`, `Entities`, EF Core |
| `HotelManagement.API` (adaptador de entrega) | Controladores `*ApiController`, `ApiLayerExtensions` y filtros de Swagger | `BL`, `Entities` |
| `HotelApp.W` (web + composición) | MVC, vistas y `Program.cs`: registra las dependencias y monta la API | `API`, `BL`, `DAL`, `Entities` |
| `HotelManagement.Tests` | Reglas de negocio con repositorios en memoria | **Solo `BL` y `Entities`** |
| `HotelManagement.IntegrationTests` | Compatibilidad del esquema, flujo con repositorios reales y API por HTTP | `DAL`, `BL`, `Entities`, `HotelApp.W` |

### 4.3 El cambio esencial, en código

**Antes** — el contrato y el negocio miraban hacia la DAL:

```csharp
// HotelManagement.DAL/Interfaces/IReservaDAL.cs
namespace HotelManagement.DAL.Interfaces
{
    public interface IReservaDAL { Task CrearAsync(Reserva reserva); /* … */ }
}

// HotelManagement.BL/Service/ReservaBL.cs
using HotelManagement.DAL.Interfaces;
public class ReservaBL : IReservaBL
{
    private readonly IReservaDAL _reservaDAL;   // depende de la DAL
}
```

**Después** — el contrato nace en el negocio y la DAL lo implementa:

```csharp
// HotelManagement.BL/Repositorios/IReservaRepositorio.cs
namespace HotelManagement.BL.Repositorios
{
    public interface IReservaRepositorio : IRepositorio<Reserva>
    {
        Task<List<Reserva>> ObtenerPorHabitacionAsync(int idHabitacion);
        Task<List<Reserva>> ObtenerPorClienteAsync(int idCliente);
    }
}

// HotelManagement.BL/Service/ReservaBL.cs
using HotelManagement.BL.Repositorios;          // ya no importa la DAL
public class ReservaBL : IReservaBL
{
    private readonly IReservaRepositorio _reservas;
    private readonly IHabitacionRepositorio _habitaciones;
    private readonly IClienteRepositorio _clientes;
    // …
}

// HotelManagement.DAL/Repositories/ReservaRP.cs
using HotelManagement.BL.Repositorios;
public class ReservaRP : RepositorioBase<Reserva>, IReservaRepositorio
{
    // implementación con EF Core
}

// HotelApp.W/Program.cs  (raíz de composición)
builder.Services.AddScoped<IReservaRepositorio, ReservaRP>();
builder.Services.AddScoped<IReservaBL, ReservaBL>();
```

La clave es que `ReservaBL` **no menciona** `HotelManagement.DAL` en ningún `using`, constructor ni `.csproj`.

### 4.4 Diagrama de dependencias DESPUÉS del refactor

```mermaid
flowchart TB
    W["HotelApp.W<br/>(MVC + composición)<br/>raíz de composición"]
    API["HotelManagement.API<br/>REST + Swagger<br/>*ApiController"]
    BL["HotelManagement.BL<br/>núcleo de dominio/aplicación<br/>ReservaBL<br/>IReservaRepositorio ← contrato aquí"]
    DAL["HotelManagement.DAL<br/>adaptador de persistencia<br/>ReservaRP : IReservaRepositorio<br/>HotelDbContext"]
    E["HotelManagement.Entities<br/>modelo de dominio<br/>Reserva + reglas"]
    EF[("EF Core<br/>SQL Server / SQLite")]
    T["HotelManagement.Tests<br/>repositorios en memoria"]
    IT["HotelManagement.IntegrationTests"]

    API --> BL
    W --> BL
    W -- "registra la capa<br/>AddHotelApi/AddHotelSwagger" --> API
    W -- "solo para registrar<br/>implementaciones" --> DAL
    BL --> E
    DAL -- "implementa los contratos" --> BL
    DAL --> E
    DAL --> EF
    T --> BL
    T --> E
    IT --> DAL
    IT -- "pruebas HTTP" --> W

    style BL fill:#e3f4e8,stroke:#1e8449
    style E fill:#e3f4e8,stroke:#1e8449
    style API fill:#e3f4e8,stroke:#1e8449
    style T fill:#e3f4e8,stroke:#1e8449
```

Comprobación de la inversión:

- Ninguna flecha sale de `BL` o `Entities` hacia `DAL` o EF.
- La flecha `DAL → BL` es la inversión: la DAL depende de la abstracción que define el negocio.
- `HotelApp.W → DAL` existe solo para el registro de dependencias (raíz de composición); los controladores no usan `HotelDbContext` ni la DAL directamente.
- `HotelManagement.Tests` no puede llegar a la DAL: no la referencia.

### 4.5 Reglas de negocio del flujo de reservas

Las reglas viven en dos lugares, según su naturaleza:

| # | Regla | Dónde se aplica |
|---|---|---|
| 1 | Cliente y habitación con id válido; fechas de entrada y salida indicadas | `Reserva.ValidarDatos()` |
| 2 | La salida debe ser posterior a la entrada (al menos una noche) | `Reserva.ValidarDatos()` |
| 3 | El cliente debe existir | `ReservaBL.ValidarYCalcularAsync` |
| 4 | La habitación debe existir y estar disponible (al crear o al cambiar de habitación) | `ReservaBL` |
| 5 | La habitación no puede tener otra reserva que se cruce en fechas (salir y entrar el mismo día sí se permite) | `Reserva.SeSolapaCon()` + `ReservaBL` |
| 6 | El total se calcula como noches × precio por noche; el precio debe ser mayor que cero | `Reserva.CalcularTotal()` + `ReservaBL` |
| 7 | No se puede eliminar un cliente ni una habitación con reservas (el esquema no tiene claves foráneas) | `ClienteBL`, `HabitacionBL` |

Si se viola una regla se lanza `ReglaNegocioException`; la API responde **422** (o **409** al intentar eliminar) con el motivo, y las pantallas MVC lo muestran en el formulario. Las entidades además declaran validaciones de datos estándar (`[Required]`, `[Range]`, `[EmailAddress]`, con mensajes en español) que no dependen de la base de datos ni alteran el esquema.

### 4.6 Cómo se verifica que las reglas se prueban sin base de datos

1. **Por referencias de proyecto.** `HotelManagement.Tests.csproj` referencia únicamente `HotelManagement.BL` y `HotelManagement.Entities`; no incluye EF Core, SqlClient ni la DAL. No puede abrir una conexión.
2. **Por sustitución.** Las pruebas construyen `ReservaBL`, `ClienteBL` y `HabitacionBL` con repositorios falsos en memoria (`Fakes/RepositoriosEnMemoria.cs`) que implementan `IReservaRepositorio`, `IHabitacionRepositorio` e `IClienteRepositorio`. Eso solo es posible porque esas interfaces pertenecen al negocio.
3. **Por prueba automática de arquitectura.** `ArquitecturaTests` falla si `BL`, `Entities` o `Tests` referencian `HotelManagement.DAL`, `Microsoft.EntityFrameworkCore*` o `Microsoft.Data.SqlClient`, tanto en el ensamblado compilado como en el `.csproj`; también falla si un controlador usa `HotelDbContext` o la DAL.
4. **Por entorno.** Las 52 pruebas unitarias terminan en milisegundos en un equipo **sin SQL Server instalado**.

Ejemplo del estilo de prueba:

```csharp
[Fact]
public async Task NoSePuedeReservarUnaHabitacionNoDisponible()
{
    var reservas = new ReservaRepositorioEnMemoria();
    var habitaciones = new HabitacionRepositorioEnMemoria(
        new Habitacion { IdHabitacion = 2, Numero = "102", Disponible = false });
    var sut = new ReservaBL(reservas, habitaciones, ClienteRepositorioEnMemoria.ConCliente(1));

    await Assert.ThrowsAsync<ReglaNegocioException>(() => sut.CrearAsync(new Reserva
    {
        IdCliente = 1,
        IdHabitacion = 2,
        FechaEntrada = new DateTime(2026, 12, 1),
        FechaSalida = new DateTime(2026, 12, 4),
    }));
}
```

### 4.7 Compatibilidad con el esquema de base de datos

El refactor **no renombró, eliminó ni cambió el tipo de ninguna columna**. Las entidades conservaron sus propiedades y `HotelDbContext` su mapeo (tablas `Reservas`, `Cliente`, `Empleado`, `Habitaciones`, `Piso`, `Build`, `Usuario`).

La versión actual añade, además, elementos **aditivos** para funcionalidad posterior (huésped/atención y catálogo de tipos de habitación):

- dos columnas opcionales en `Reservas`: `Huesped` y `AtendidoPor` (`nvarchar(120) NULL`);
- una tabla independiente `TipoHabitacion`;
- `AsegurarColumnasReserva()` agrega esas columnas a una base ya creada, sin recrearla ni perder datos.

La compatibilidad se verifica en dos pruebas:

- `EsquemaSqlServer_EsIdenticoAlDeAntesDelRefactor` genera el DDL de SQL Server desde el modelo actual y lo compara con la instantánea del esquema original (`EsquemaSqlServer_AntesDelRefactor.sql`), excluyendo **solo** esas adiciones explícitas; el resto debe ser idéntico línea por línea.
- `TablaReservas_ConservaSusColumnas` comprueba una a una que las columnas originales de `Reservas` siguen existiendo con el mismo tipo, que las nuevas son opcionales y que las reglas de dominio (`Noches`) no generan columnas.

Es decir: una base de datos creada con el esquema anterior sigue funcionando; el sistema no exige migraciones destructivas.

### 4.8 Cambios de comportamiento declarados

| Antes | Ahora | Motivo |
|---|---|---|
| Se aceptaba cualquier reserva | Se rechazan las que violan las reglas (422) | Objetivo de la práctica |
| `Total` lo enviaba el cliente | `Total` = noches × precio por noche | Regla de negocio; evita totales falsos |
| Clientes, empleados y habitaciones en memoria | Se guardan en sus tablas (`Cliente`, `Empleado`, `Habitaciones`), que ya existían en el esquema | Usar los repositorios de forma uniforme |
| `PUT`/`DELETE` de un id inexistente: 500 o «eliminado correctamente» | 404 | Corrección de la API |
| Se aceptaban registros vacíos o con valores absurdos (precio negativo) | 400 con el detalle de cada campo | Validaciones del dominio |
| Se podía borrar un cliente o una habitación con reservas | 409 y no se borra | Regla de integridad |

### 4.9 Limitaciones conocidas (fuera del alcance)

- **Concurrencia:** la comprobación de solapamiento y la inserción no son atómicas; dos reservas simultáneas idénticas podrían pasar ambas. Resolverlo exige una transacción serializable o una restricción en la base, lo que cambiaría el esquema que la práctica pide conservar.
- **Fechas:** se tratan como fechas de calendario (sin hora ni zona horaria); se aceptan reservas en fechas pasadas, como en el sistema original.
- **Seguridad:** el inicio de sesión de ejemplo (`AccountController`) y el almacenamiento de la clave en texto plano vienen del proyecto original y no forman parte de esta práctica.

---

## 5. Verificación (resumen)

Comandos y resultado actual (detalle completo en `docs/02-Evidencias-de-Verificacion.md`):

```bash
dotnet build "Gestion del Hotel Crown.slnx" --no-incremental
# Build succeeded. 0 Warning(s), 0 Error(s)

dotnet test "Gestion del Hotel Crown.slnx"
# HotelManagement.Tests ............ 52 aprobadas, 0 fallos
# HotelManagement.IntegrationTests . 16 aprobadas, 0 fallos
# Total: 68 pruebas, 0 fallos
```

La verificación incluye:

1. **Reserva exitosa** por API con total calculado por el sistema (3 noches × 80 = 240) y por la interfaz MVC.
2. **Reserva rechazada** por regla de negocio (solapamiento, fechas invertidas, habitación no disponible, cliente inexistente) con código 422 y motivo.
3. **Reglas sin base de datos**: 52 pruebas unitarias con repositorios en memoria y una prueba de arquitectura que impide que BL/Entities/API/Tests referencien la DAL o EF.
4. **Compatibilidad de esquema**: comparación automática del DDL y conservación de las columnas originales de `Reservas`.

---

## 6. Reproducir

```bash
git checkout refactor/capa-api-y-desacoplamiento
dotnet build "Gestion del Hotel Crown.slnx"
dotnet test  "Gestion del Hotel Crown.slnx"
cd HotelApp.W
dotnet run --launch-profile http     # http://localhost:5290  ·  /swagger
```

En desarrollo la aplicación usa SQLite (`HotelApp.W/Crown.db`) y se crea sola; en producción usa SQL Server con la cadena `DefaultConnection` (configurable con `"DatabaseProvider"` en `appsettings*.json`).
