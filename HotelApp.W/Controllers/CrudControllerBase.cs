using HotelManagement.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HotelApp.W.Controllers
{
    /// <summary>Operaciones CRUD compartidas por los controladores MVC de entidades.</summary>
    public sealed record CrudMvcDelegados<TEntity>(
        Func<Task<List<TEntity>>> ObtenerTodos,
        Func<int, Task<TEntity?>> ObtenerPorId,
        Func<TEntity, Task> Crear,
        Func<TEntity, Task<bool>> Actualizar,
        Func<int, Task<bool>> Eliminar,
        Func<TEntity, string> Descripcion)
        where TEntity : class;

    /// <summary>
    /// Esqueleto CRUD de MVC. Los hook permiten conservar las particularidades de cada módulo
    /// (listas desplegables, mensajes de error y valores iniciales) sin repetir el esqueleto.
    /// </summary>
    public abstract class CrudControllerBase<TEntity> : Controller
        where TEntity : class
    {
        private readonly CrudMvcDelegados<TEntity> _d;

        protected CrudControllerBase(CrudMvcDelegados<TEntity> delegados) => _d = delegados;

        /// <summary>Listas auxiliares para Create/Edit.</summary>
        protected virtual Task CargarListasAsync(TEntity? entidad) => Task.CompletedTask;

        /// <summary>Datos adicionales para Index.</summary>
        protected virtual Task CargarIndexAsync() => Task.CompletedTask;

        /// <summary>Modelo inicial del formulario Create (null = vista vacía).</summary>
        protected virtual TEntity? NuevoModelo() => null;

        /// <summary>True si Edit debe devolver 404 cuando la actualización no encuentra el registro.</summary>
        protected virtual bool NotFoundSiActualizarFalla => false;

        /// <summary>True si DeleteConfirmed muestra las reglas de negocio en TempData.</summary>
        protected virtual bool TempDataErrorAlEliminar => false;

        /// <summary>True si Create/Edit muestran las reglas de negocio en ModelState.</summary>
        protected virtual bool ModelStateErrorAlGuardar => false;

        public async Task<IActionResult> Index()
        {
            await CargarIndexAsync();
            return View(await _d.ObtenerTodos());
        }

        public async Task<IActionResult> Details(int id)
        {
            var entidad = await _d.ObtenerPorId(id);
            return entidad is null ? NotFound() : View(entidad);
        }

        public async Task<IActionResult> Create()
        {
            await CargarListasAsync(null);
            var modelo = NuevoModelo();
            return modelo is null ? View() : View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> Create(TEntity entidad)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _d.Crear(entidad);
                    return RedirectToAction(nameof(Index));
                }
                catch (ReglaNegocioException ex) when (ModelStateErrorAlGuardar)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CargarListasAsync(entidad);
            return View(entidad);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entidad = await _d.ObtenerPorId(id);
            if (entidad is null)
                return NotFound();

            await CargarListasAsync(entidad);
            return View(entidad);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> Edit(TEntity entidad)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var actualizado = await _d.Actualizar(entidad);
                    if (NotFoundSiActualizarFalla && !actualizado)
                        return NotFound();

                    return RedirectToAction(nameof(Index));
                }
                catch (ReglaNegocioException ex) when (ModelStateErrorAlGuardar)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CargarListasAsync(entidad);
            return View(entidad);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entidad = await _d.ObtenerPorId(id);
            if (entidad is null)
                return NotFound();

            ViewBag.Descripcion = _d.Descripcion(entidad);
            return View("ConfirmDelete", id);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _d.Eliminar(id);
            }
            catch (ReglaNegocioException ex) when (TempDataErrorAlEliminar)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
