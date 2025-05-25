using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.AccesoDatos.Repositorio.IRepositorio;
using SistemaInventario.Modelos;
using SistemaInventario.Modelos.ViewModels;
using SistemaInventario.Utilidades;
using Stripe.Checkout;
using System.Security.Claims;

namespace SistemaInventario.Areas.Inventario.Controllers
{
	[Area("Inventario")]
	public class CarroController : Controller
	{
		private readonly IUnidadTrabajo _unidadTrabajo;
		private string _webURL;

		[BindProperty]
		public CarroCompraVM carroCompraVM { get; set; }

        public CarroController(IUnidadTrabajo unidadTrabajo, IConfiguration configuration)
        {
			_unidadTrabajo = unidadTrabajo;
			_webURL = configuration.GetValue<string>("DomainsURL:WEB_URL");
        }

        [Authorize]
        public  async Task<IActionResult> Index()
		{
			var claimIdentity = (ClaimsIdentity)User.Identity;
			var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);

			carroCompraVM = new CarroCompraVM();
			carroCompraVM.Orden = new Modelos.Orden();
			carroCompraVM.CarroCompraLista = await _unidadTrabajo.CarroCompra.ObtenerTodos(u => u.UsuarioAplicacionID == claim.Value,
																						  incluirPropiedades:"Producto");

			carroCompraVM.Orden.TotalOrden = 0;
			carroCompraVM.Orden.UsuarioAplicacionID = claim.Value;

			foreach (var lista in carroCompraVM.CarroCompraLista)
			{
				lista.Precio = lista.Producto.Precio;
				carroCompraVM.Orden.TotalOrden += (lista.Precio * lista.Cantidad);
			}

			return View(carroCompraVM);
		}

		public async Task<IActionResult> mas(int carroId)
		{
			var carroCompras = await _unidadTrabajo.CarroCompra.ObtenerPrimero(c => c.Id == carroId);
			carroCompras.Cantidad += 1;
			await _unidadTrabajo.Guardar();

			return RedirectToAction("Index");
		}

		public async Task<IActionResult> menos(int carroId)
		{
			var carroCompras = await _unidadTrabajo.CarroCompra.ObtenerPrimero(c => c.Id == carroId);
			
			if(carroCompras.Cantidad == 1)
			{
				var carroLista = await _unidadTrabajo.CarroCompra.ObtenerTodos(c => c.UsuarioAplicacionID == carroCompras.UsuarioAplicacionID);
				var numeroProductos = carroLista.Count();
				_unidadTrabajo.CarroCompra.Remover(carroCompras);
                await _unidadTrabajo.Guardar();
                HttpContext.Session.SetInt32(DS.ssCarroCompras, numeroProductos - 1);
			}
			else
			{
				carroCompras.Cantidad -= 1;
				await _unidadTrabajo.Guardar();
			}

			return RedirectToAction("Index");
		}

        public async Task<IActionResult> remover(int carroId)
        {
            var carroCompras = await _unidadTrabajo.CarroCompra.ObtenerPrimero(c => c.Id == carroId);

            var carroLista = await _unidadTrabajo.CarroCompra.ObtenerTodos(c => c.UsuarioAplicacionID == carroCompras.UsuarioAplicacionID);
            var numeroProductos = carroLista.Count();
            _unidadTrabajo.CarroCompra.Remover(carroCompras);
            await _unidadTrabajo.Guardar();
            HttpContext.Session.SetInt32(DS.ssCarroCompras, numeroProductos - 1);

            return RedirectToAction("Index");
        }

		public async Task<IActionResult> Proceder()
		{
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);

			carroCompraVM = new CarroCompraVM()
			{
				Orden = new Modelos.Orden(),
				CarroCompraLista = await _unidadTrabajo.CarroCompra.ObtenerTodos(c => c.UsuarioAplicacionID == claim.Value,
																				incluirPropiedades: "Producto"),
				Compania = await _unidadTrabajo.Compania.ObtenerPrimero()
			};

			carroCompraVM.Orden.TotalOrden = 0;
			carroCompraVM.Orden.UsuarioAplicacion = await _unidadTrabajo.UsuarioAplicacion.ObtenerPrimero(u => u.Id == claim.Value);

			foreach (var lista in carroCompraVM.CarroCompraLista)
			{
				lista.Precio = lista.Producto.Precio;
				carroCompraVM.Orden.TotalOrden += (lista.Precio * lista.Cantidad);
			}

			carroCompraVM.Orden.NombreCliente = carroCompraVM.Orden.UsuarioAplicacion.Nombre + " " + carroCompraVM.Orden.UsuarioAplicacion.Apellidos;
			carroCompraVM.Orden.Telefono = carroCompraVM.Orden.UsuarioAplicacion.PhoneNumber;
			carroCompraVM.Orden.Direccion = carroCompraVM.Orden.UsuarioAplicacion.Direccion;
			carroCompraVM.Orden.Pais = carroCompraVM.Orden.UsuarioAplicacion.Pais;
			carroCompraVM.Orden.Ciudad = carroCompraVM.Orden.UsuarioAplicacion.Ciudad;

			foreach(var lista in carroCompraVM.CarroCompraLista)
			{
				var producto = await _unidadTrabajo.BodegaProducto.ObtenerPrimero(b => b.ProductoID == lista.ProductoID && b.BodegaID == carroCompraVM.Compania.BodegaVentaID);
				if(lista.Cantidad > producto.Cantidad)
				{
					TempData[DS.Error] = "La cantidad del producto " + lista.Producto.Descripcion + " excede al stock actual (" + producto.Cantidad + ")";
					return RedirectToAction("Index");
				}
			}

			return View(carroCompraVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Proceder(CarroCompraVM carroCompraVM)
        {
            var claimIdentidad = (ClaimsIdentity)User.Identity;
            var claim = claimIdentidad.FindFirst(ClaimTypes.NameIdentifier);

            carroCompraVM.CarroCompraLista = await _unidadTrabajo.CarroCompra.ObtenerTodos(
                                                 c => c.UsuarioAplicacionID == claim.Value,
                                                 incluirPropiedades: "Producto");
            carroCompraVM.Compania = await _unidadTrabajo.Compania.ObtenerPrimero();
            carroCompraVM.Orden.TotalOrden = 0;
            carroCompraVM.Orden.UsuarioAplicacionID = claim.Value;
            carroCompraVM.Orden.FechaOrden = DateTime.Now;

            foreach (var lista in carroCompraVM.CarroCompraLista)
            {
                lista.Precio = lista.Producto.Precio;
                carroCompraVM.Orden.TotalOrden += (lista.Precio + lista.Cantidad);
            }
            // Controlar Stock
            foreach (var lista in carroCompraVM.CarroCompraLista)
            {
                var producto = await _unidadTrabajo.BodegaProducto.ObtenerPrimero(b => b.ProductoID == lista.ProductoID &&
                                                                         b.BodegaID == carroCompraVM.Compania.BodegaVentaID);
                if (lista.Cantidad > producto.Cantidad)
                {
                    TempData[DS.Error] = "La Cantidad del Producto " + lista.Producto.Descripcion +
                                        " Excede al Stock actual (" + producto.Cantidad + ")";
                    return RedirectToAction("Index");
                }
            }
            carroCompraVM.Orden.EstadoOrden = DS.EstadoPendiente;
            carroCompraVM.Orden.EstadoPago = DS.PagoEstadoPendiente;
            await _unidadTrabajo.Orden.Agregar(carroCompraVM.Orden);
            await _unidadTrabajo.Guardar();
            // Grabar Detalle Orden
            foreach (var lista in carroCompraVM.CarroCompraLista)
            {
                DetalleOrden ordenDetalle = new DetalleOrden()
                {
                    ProductoID = lista.ProductoID,
                    OrdenID = carroCompraVM.Orden.Id,
                    Precio = lista.Precio,
                    Cantidad = lista.Cantidad
                };
                await _unidadTrabajo.DetalleOrden.Agregar(ordenDetalle);
                await _unidadTrabajo.Guardar();
            }
            // Stripe
            var usuario = await _unidadTrabajo.UsuarioAplicacion.ObtenerPrimero(u => u.Id == claim.Value);
            var options = new SessionCreateOptions
            {
                SuccessUrl = _webURL + $"inventario/carro/OrdenConfirmacion?id={carroCompraVM.Orden.Id}",
                CancelUrl = _webURL + "inventario/carro/index",
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                CustomerEmail = usuario.Email
            };
            foreach (var lista in carroCompraVM.CarroCompraLista)
            {
                var sessionLineItem = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions()
                    {
                        UnitAmount = (long)(lista.Precio * 100),  // $20  => 200
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = lista.Producto.Descripcion
                        }
                    },
                    Quantity = lista.Cantidad
                };
                options.LineItems.Add(sessionLineItem);
            }
            var service = new SessionService();
            Session session = service.Create(options);
            _unidadTrabajo.Orden.ActualizarPagoStripeID(carroCompraVM.Orden.Id, session.Id, session.PaymentIntentId);
            await _unidadTrabajo.Guardar();
            Response.Headers.Add("Location", session.Url);  // Redirecciona a Stripe
            return new StatusCodeResult(303);
        }

        public async Task<IActionResult> OrdenConfirmacion(int id)
		{
			var orden = await _unidadTrabajo.Orden.ObtenerPrimero(o => o.Id == id, incluirPropiedades:"UsuarioAplicacion");
			var service = new SessionService();
			Session session = service.Get(orden.SessionID);
            var carroCompra = await _unidadTrabajo.CarroCompra.ObtenerTodos(u => u.UsuarioAplicacionID == orden.UsuarioAplicacionID);

            if (session.PaymentStatus.ToLower() == "paid")
			{
				_unidadTrabajo.Orden.ActualizarPagoStripeID(id, session.Id, session.PaymentIntentId);
				_unidadTrabajo.Orden.ActualizarEstado(id, DS.EstadoAprobado, DS.PagoEstadoAprobado);
				await _unidadTrabajo.Guardar();

                // Disminuir stock bodega de ventas.
                var compania = await _unidadTrabajo.Compania.ObtenerPrimero();
				foreach (var lista in carroCompra)
                {
					var bodegaProducto = new BodegaProducto();
					bodegaProducto = await _unidadTrabajo.BodegaProducto.ObtenerPrimero(b => b.ProductoID == lista.ProductoID &&
																					   b.BodegaID == compania.BodegaVentaID);

					await _unidadTrabajo.KardexInventario.RegistrarKardex(bodegaProducto.Id, "Salida", "Venta - Orden #" + id, 
																		  bodegaProducto.Cantidad, lista.Cantidad, orden.UsuarioAplicacionID);

					bodegaProducto.Cantidad -= lista.Cantidad;
					await _unidadTrabajo.Guardar();
				}
			}

			// Borrar carro de compras.
			List<CarroCompra> carroCompraLista = carroCompra.ToList();
			_unidadTrabajo.CarroCompra.RemoverRango(carroCompraLista);
			await _unidadTrabajo.Guardar();
			HttpContext.Session.SetInt32(DS.ssCarroCompras, 0);

			return View(id);
		}
    }
}
