using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.AccesoDatos.Repositorio.IRepositorio;
using SistemaInventario.Modelos;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = DS.Role_Admin)]
    public class CategoriaController : Controller
    {
        private readonly IUnidadTrabajo _unidadTrabajo;
        
        public CategoriaController(IUnidadTrabajo unidadTrabajo)
        {
            _unidadTrabajo = unidadTrabajo;
        }

        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> Upsert(int? id)
        {
            Categoria categoria = new Categoria();

            if(id == null)
            {
                // Crear una nueva categoria
                categoria.Estado = true;
                return View(categoria);
            }

            // Actualizar categoria (categoria existente)
            categoria = await _unidadTrabajo.Categoria.Obtener(id.GetValueOrDefault());
            if(categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        #region API
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var todos = await _unidadTrabajo.Categoria.ObtenerTodos();
            return Json(new { data = todos });
        }

        [ActionName("ValidarNombre")]
        public async Task<IActionResult> ValidarNombre(string nombre, int id = 0)
        {
            bool valor = false;
            var lista = await _unidadTrabajo.Categoria.ObtenerTodos();

            if(id == 0)
            {
                valor = lista.Any(b => b.Nombre.ToLower().Trim() == nombre.ToLower().Trim());
            }
            else
            {
				valor = lista.Any(b => b.Nombre.ToLower().Trim() == nombre.ToLower().Trim() && id != b.Id);
			}

            if (valor)
            {
                return Json(new { data = true });
            }
			return Json(new { data = false });
		}

		[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Categoria categoria)
        {
            if(ModelState.IsValid)
            {
                if (categoria.Id == 0)
                {
                    await _unidadTrabajo.Categoria.Agregar(categoria);
                    TempData[DS.Exitosa] = "Categoria creada con éxito";
                }
                else
                {
                    _unidadTrabajo.Categoria.Actualizar(categoria);
					TempData[DS.Exitosa] = "Categoria actualizada con éxito";
				}
                await _unidadTrabajo.Guardar();
                return RedirectToAction(nameof(Index));
            }
			TempData[DS.Error] = "Error en las categorias";
			return View(categoria);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _unidadTrabajo.Categoria.Obtener(id);
            if (categoria == null)
            {
                return Json(new { success = false, message = "Error al eliminar categoria" });
            }
            _unidadTrabajo.Categoria.Remover(categoria);
            await _unidadTrabajo.Guardar();
            return Json(new { success = true, message = "Categoria eliminada con éxito" });
        }
        #endregion
    }
}
