using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaInventario.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos.Configuracion
{
    internal class InventarioConfiguracion : IEntityTypeConfiguration<Inventario>
    {
        public void Configure(EntityTypeBuilder<Inventario> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.BodegaID).IsRequired();
            builder.Property(x => x.UsuarioAplicacionID).IsRequired();
            builder.Property(x => x.FechaInicio).IsRequired();
            builder.Property(x => x.FechaFinal).IsRequired();
            builder.Property(x => x.Estado).IsRequired();

            // Relaciones
            builder.HasOne(x => x.Bodega).WithMany().HasForeignKey(x => x.BodegaID).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.UsuarioAplicacion).WithMany().HasForeignKey(x => x.UsuarioAplicacionID).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
