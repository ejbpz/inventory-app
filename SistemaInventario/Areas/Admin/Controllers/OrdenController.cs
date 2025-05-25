using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.AccesoDatos.Repositorio.IRepositorio;
using SistemaInventario.Modelos;
using SistemaInventario.Modelos.ViewModels;
using SistemaInventario.Utilidades;
using System.Security.Claims;

namespace SistemaInventario.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrdenController : Controller
    {
        private readonly IUnidadTrabajo _unidadTrabajo;
        [BindProperty]
        public DetalleOrdenVM detalleOrdenVM { get; set; }

        public OrdenController(IUnidadTrabajo unidadTrabajo)
        {
            _unidadTrabajo = unidadTrabajo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Detalle(int id)
        {
            detalleOrdenVM = new DetalleOrdenVM()
            {
                Orden = await _unidadTrabajo.Orden.ObtenerPrimero(o => o.Id == id, incluirPropiedades: "UsuarioAplicacion"),
                DetalleOrdenLista = await _unidadTrabajo.DetalleOrden.ObtenerTodos(d => d.OrdenID == id, incluirPropiedades: "Producto")
            };

            return View(detalleOrdenVM);
        }

        [Authorize(Roles = DS.Role_Admin)]
        public async Task<IActionResult> Procesar(int id)
        {
            var orden = await _unidadTrabajo.Orden.ObtenerPrimero(o => o.Id == id);
            orden.EstadoOrden = DS.EstadoEnProceso;
            await _unidadTrabajo.Guardar();

            TempData[DS.Exitosa] = "Orden cambiada a \"Estado en Proceso\"";
            return RedirectToAction("Detalle", new { id = id });
        }

        [HttpPost]
        [Authorize(Roles = DS.Role_Admin)]
        public async Task<IActionResult> EnviarOrden(DetalleOrdenVM detalleOrdenVM)
        {
            var orden = await _unidadTrabajo.Orden.ObtenerPrimero(o => o.Id == detalleOrdenVM.Orden.Id);
            orden.EstadoOrden = DS.EstadoEnviado;
            orden.Carrier = detalleOrdenVM.Orden.Carrier;
            orden.NumeroEnvio = detalleOrdenVM.Orden.NumeroEnvio;
            orden.FechaEnvio = DateTime.Now;

            await _unidadTrabajo.Guardar();

            TempData[DS.Exitosa] = "Orden cambiada a \"Estado Enviado\"";
            return RedirectToAction("Detalle", new { id = detalleOrdenVM.Orden.Id });
        }

        #region API
        [HttpGet]
        public async Task<IActionResult> ObtenerOrdenLista(string estado)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            IEnumerable<Orden> todos;

            // Validar rol usuario
            if(User.IsInRole(DS.Role_Admin))
            {
                todos = await _unidadTrabajo.Orden.ObtenerTodos(o => o.EstadoOrden != DS.EstadoPendiente, 
                                                                incluirPropiedades:"UsuarioAplicacion");
            }
            else
            {
                todos = await _unidadTrabajo.Orden.ObtenerTodos(o => o.UsuarioAplicacionID == claim.Value &&
                                                                o.EstadoOrden != DS.EstadoPendiente,
                                                                incluirPropiedades: "UsuarioAplicacion");
            }

            // Validar estado
            switch (estado)
            {
                case "aprobado":
                    todos = todos.Where(o => o.EstadoOrden == DS.EstadoAprobado);
                    break;
                case "completado":
                    todos = todos.Where(o => o.EstadoOrden == DS.EstadoEnviado);
                    break;
                default:
                    break;
            }

            return Json(new { data = todos });
        }
        #endregion
    }
}
