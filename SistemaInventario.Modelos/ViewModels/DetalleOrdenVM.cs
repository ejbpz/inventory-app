using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.Modelos.ViewModels
{
    public class DetalleOrdenVM
    {
        public Compania Compania { get; set; }
        public Orden Orden { get; set; }
        public IEnumerable<DetalleOrden> DetalleOrdenLista { get; set; }
    }
}
