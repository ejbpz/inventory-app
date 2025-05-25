using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.Modelos
{
    public class Inventario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UsuarioAplicacionID { get; set; }
        [ForeignKey("UsuarioAplicacionID")]
        public UsuarioAplicacion UsuarioAplicacion { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }
        [Required]
        public DateTime FechaFinal { get; set; }

        [Required(ErrorMessage = "La bodega es obligatoria.")]
        public int BodegaID { get; set; }
        [ForeignKey("BodegaID")]
        public Bodega Bodega { get; set; }

        [Required]
        public bool Estado { get; set; }
    }
}
