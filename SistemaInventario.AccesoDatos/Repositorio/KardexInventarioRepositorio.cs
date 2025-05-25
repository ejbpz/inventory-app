using Microsoft.EntityFrameworkCore;
using SistemaInventario.AccesoDatos.Data;
using SistemaInventario.AccesoDatos.Repositorio.IRepositorio;
using SistemaInventario.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos.Repositorio
{
    public class KardexInventarioRepositorio : Repositorio<KardexInventario>, IKardexInventarioRepositorio
    {
        private readonly ApplicationDbContext _context;

        public KardexInventarioRepositorio(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task RegistrarKardex(int bodegaProductoID, string tipo, string detalle, int stockAnterior, int cantidad, string usuarioID)
        {
            var bodegaProducto = await _context.BodegasProductos.Include(b => b.Producto).FirstOrDefaultAsync(b => b.Id == bodegaProductoID);
            if(tipo == "Entrada")
            {
                KardexInventario kardex = new KardexInventario();
                kardex.BodegaProductoID = bodegaProductoID;
                kardex.Tipo = tipo;
                kardex.Detalle = detalle;
                kardex.StockAnterior = stockAnterior;
                kardex.Cantidad = cantidad;
                kardex.Costo = bodegaProducto.Producto.Costo;
                kardex.Stock = stockAnterior + cantidad;
                kardex.Total = kardex.Stock * kardex.Costo;
                kardex.UsuarioAplicacionID = usuarioID;
                kardex.FechaRegistro = DateTime.Now;

                await _context.KardexInventarios.AddAsync(kardex);
                await _context.SaveChangesAsync();
            }
            
            if(tipo == "Salida")
            {
                KardexInventario kardex = new KardexInventario();
                kardex.BodegaProductoID = bodegaProductoID;
                kardex.Tipo = tipo;
                kardex.Detalle = detalle;
                kardex.StockAnterior = stockAnterior;
                kardex.Cantidad = cantidad;
                kardex.Costo = bodegaProducto.Producto.Costo;
                kardex.Stock = stockAnterior - cantidad;
                kardex.Total = kardex.Stock * kardex.Costo;
                kardex.UsuarioAplicacionID = usuarioID;
                kardex.FechaRegistro = DateTime.Now;

                await _context.KardexInventarios.AddAsync(kardex);
                await _context.SaveChangesAsync();
            }
        }
    }
}
