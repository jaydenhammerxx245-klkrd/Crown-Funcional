using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    /// <summary>
    /// Operaciones CRUD compartidas por las 8 APIs. Cada controlador concreto solo aporta
    /// sus delegados (BL) y las excepciones de reglas de negocio que quiere traducir.
    /// </summary>
    public sealed record CrudApiDelegados<TEntity, TResponse>(
        Func<Task<List<TEntity>>> ObtenerTodos,
        Func<int, Task<TEntity?>> ObtenerPorId,
        Func<TEntity, Task> Crear,
        Func<TEntity, Task<bool>> Actualizar,
        Func<int, Task<bool>> Eliminar,
        Func<TEntity, int> ObtenerId,
        Action<TEntity>? ReiniciarId = null,
        Func<TEntity, TResponse>? Proyectar = null,
        Func<ReglaNegocioException, ObjectResult>? MapearRegla = null)
        where TEntity : class;

    /// <summary>Respuestas Problem comunes, creadas sin necesitar una instancia del controlador.</summary>
    public static class ProblemasApi
    {
        public static ObjectResult ReglaNegocio(ReglaNegocioException ex, int statusCode)
            => new ObjectResult(new ProblemDetails
            {
                Title = "Regla de negocio violada",
                Detail = ex.Message,
                Status = statusCode,
            })
            {
                StatusCode = statusCode,
            };
    }

    /// <summary>Base CRUD para API REST. Las derivadas conservan [Route], [ApiController] y su nombre.</summary>
    public abstract class ApiCrudControllerBase<TEntity, TResponse> : ControllerBase
        where TEntity : class
    {
        private readonly CrudApiDelegados<TEntity, TResponse> _d;
        private readonly Func<TEntity, TResponse> _proyectar;

        protected ApiCrudControllerBase(CrudApiDelegados<TEntity, TResponse> delegados)
        {
            _d = delegados;
            _proyectar = delegados.Proyectar ?? (entidad => (TResponse)(object)entidad);
        }

        /// <summary>Lista todos los registros.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TResponse>>> Get()
            => Ok((await _d.ObtenerTodos()).Select(_proyectar).ToList());

        /// <summary>Obtiene un registro por su id.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TResponse>> GetById(int id)
        {
            var entidad = await _d.ObtenerPorId(id);
            return entidad is null ? NotFound() : Ok(_proyectar(entidad));
        }

        /// <summary>Crea un registro.</summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TResponse>> Post(TEntity entidad)
        {
            try
            {
                _d.ReiniciarId?.Invoke(entidad);
                await _d.Crear(entidad);
                return CreatedAtAction(nameof(GetById), new { id = _d.ObtenerId(entidad) }, _proyectar(entidad));
            }
            catch (ReglaNegocioException ex) when (_d.MapearRegla is not null)
            {
                return _d.MapearRegla!(ex);
            }
        }

        /// <summary>Actualiza un registro.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TResponse>> Put(int id, TEntity entidad)
        {
            if (id != _d.ObtenerId(entidad))
                return BadRequest(new { mensaje = "El id de la URL no coincide con el del cuerpo." });

            try
            {
                if (!await _d.Actualizar(entidad))
                    return NotFound();
                return Ok(_proyectar(entidad));
            }
            catch (ReglaNegocioException ex) when (_d.MapearRegla is not null)
            {
                return _d.MapearRegla!(ex);
            }
        }

        /// <summary>Elimina un registro.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                return await _d.Eliminar(id) ? NoContent() : NotFound();
            }
            catch (ReglaNegocioException ex) when (_d.MapearRegla is not null)
            {
                return _d.MapearRegla!(ex);
            }
        }
    }
}
