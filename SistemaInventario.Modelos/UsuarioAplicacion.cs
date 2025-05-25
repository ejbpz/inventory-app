using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.Modelos
{
    public class UsuarioAplicacion : IdentityUser
    {
        [Required(ErrorMessage = "El nombre es requerido.")]
        [MaxLength(80, ErrorMessage = "Nombre debe ser máximo de 80 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son requeridos.")]
        [MaxLength(80, ErrorMessage = "Apellidos deben ser máximo de 80 caracteres.")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "La dirección es requerida.")]
        [MaxLength(200, ErrorMessage = "Dirección debe ser máximo de 200 caracteres.")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "La ciudad es requerida.")]
        [MaxLength(60, ErrorMessage = "Ciudad debe ser máximo de 60 caracteres.")]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "El país es requerido.")]
        [MaxLength(60, ErrorMessage = "País debe ser máximo de 60 caracteres.")]
        public string Pais { get; set; }

        [NotMapped]
        public string Role { get; set; }
    }
}
