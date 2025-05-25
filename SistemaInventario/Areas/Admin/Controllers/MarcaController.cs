using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.AccesoDatos.Repositorio.IRepositorio;
using SistemaInventario.Modelos;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = DS.Role_Admin)]
    public class MarcaController : Controller
    {
        private readonly IUnidadTrabajo _unidadTrabajo;
        
        public MarcaController(IUnidadTrabajo unidadTrabajo)
        {
            _unidadTrabajo = unidadTrabajo;
        }

        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> Upsert(int? id)
        {
            Marca marca = new Marca();

            if(id == null)
            {
                // Crear una nueva marca
                marca.Estado = true;
                return View(marca);
            }

            // Actualizar marca (marca existente)
            marca = await _unidadTrabajo.Marca.Obtener(id.GetValueOrDefault());
            if(marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        #region API
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var todos = await _unidadTrabajo.Marca.ObtenerTodos();
            return Json(new { data = todos });
        }

        [ActionName("ValidarNombre")]
        public async Task<IActionResult> ValidarNombre(string nombre, int id = 0)
        {
            bool valor = false;
            var lista = await _unidadTrabajo.Marca.ObtenerTodos();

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
        public async Task<IActionResult> Upsert(Marca marca)
        {
            if(ModelState.IsValid)
            {
                if (marca.Id == 0)
                {
                    await _unidadTrabajo.Marca.Agregar(marca);
                    TempData[DS.Exitosa] = "Marca creada con éxito";
                }
                else
                {
                    _unidadTrabajo.Marca.Actualizar(marca);
					TempData[DS.Exitosa] = "Marca actualizada con éxito";
				}
                await _unidadTrabajo.Guardar();
                return RedirectToAction(nameof(Index));
            }
			TempData[DS.Error] = "Error en las marcas";
			return View(marca);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var marca = await _unidadTrabajo.Marca.Obtener(id);
            if (marca == null)
            {
                return Json(new { success = false, message = "Error al eliminar marca" });
            }
            _unidadTrabajo.Marca.Remover(marca);
            await _unidadTrabajo.Guardar();
            return Json(new { success = true, message = "Marca eliminada con éxito" });
        }
        #endregion
    }
}
