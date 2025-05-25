using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.Modelos
{
    public class InventarioDetalle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InventarioID { get; set; }
        [ForeignKey("InventarioID")]
        public Inventario Inventario { get; set; }

        [Required]
        public int ProductoID { get; set; }
        [ForeignKey("ProductoID")]
        public Producto Producto { get; set; }

        [Required]
        public int StockAnterior {  get; set; }

        [Required]
        public int Cantidad {  get; set; }
    }
}
