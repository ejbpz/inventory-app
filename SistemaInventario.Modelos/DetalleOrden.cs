using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.Modelos
{
    public class DetalleOrden
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int OrdenID { get; set; }
        [ForeignKey("OrdenID")]
        public Orden Orden { get; set; }
        
        [Required]
        public int ProductoID { get; set; }
        [ForeignKey("ProductoID")]
        public Producto Producto { get; set; }

        public int Cantidad { get; set; }

        public double Precio { get; set; }
    }
}
