using Microsoft.AspNetCore.Mvc.Rendering;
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
    public class OrdenRepositorio : Repositorio<Orden>, IOrdenRepositorio
    {
        private readonly ApplicationDbContext _context;

        public OrdenRepositorio(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Actualizar(Orden orden)
        {
            _context.Update(orden);
        }

        public void ActualizarEstado(int id, string ordenEstado, string pagoEstado)
        {
            var orderDB = _context.Ordenes.FirstOrDefault(o => o.Id == id);
            if(orderDB != null)
            {
                orderDB.EstadoOrden = ordenEstado;
                orderDB.EstadoPago = pagoEstado;
            }
        }

        public void ActualizarPagoStripeID(int id, string sessionID, string transaccionID)
        {
            var orderDB = _context.Ordenes.FirstOrDefault(o => o.Id == id);
            if (orderDB != null)
            {
                if(!string.IsNullOrEmpty(sessionID) && !string.IsNullOrWhiteSpace(sessionID))
                {
                    orderDB.SessionID = sessionID;
                }
                
                if(!string.IsNullOrEmpty(transaccionID) && !string.IsNullOrWhiteSpace(transaccionID))
                {
                    orderDB.TransaccionID = transaccionID;
                    orderDB.FechaPago = DateTime.Now;
                }
            }
        }
    }
}
