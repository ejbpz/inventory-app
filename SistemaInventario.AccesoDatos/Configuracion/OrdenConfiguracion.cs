using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaInventario.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos.Configuracion
{
    internal class OrdenConfiguracion : IEntityTypeConfiguration<Orden>
    {
        public void Configure(EntityTypeBuilder<Orden> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.UsuarioAplicacionID).IsRequired();
            builder.Property(x => x.FechaOrden).IsRequired();
            builder.Property(x => x.TotalOrden).IsRequired();
            builder.Property(x => x.EstadoOrden).IsRequired();
            builder.Property(x => x.EstadoPago).IsRequired();
            builder.Property(x => x.NombreCliente).IsRequired();
            builder.Property(x => x.NumeroEnvio).IsRequired(false);
            builder.Property(x => x.Carrier).IsRequired(false);
            builder.Property(x => x.TransaccionID).IsRequired(false);
            builder.Property(x => x.SessionID).IsRequired(false);
            builder.Property(x => x.Telefono).IsRequired(false);
            builder.Property(x => x.Direccion).IsRequired(false);
            builder.Property(x => x.Ciudad).IsRequired(false);
            builder.Property(x => x.Pais).IsRequired(false);

            builder.HasOne(x => x.UsuarioAplicacion).WithMany().HasForeignKey(x => x.UsuarioAplicacionID).OnDelete(DeleteBehavior.NoAction); 
        }
    }
}
