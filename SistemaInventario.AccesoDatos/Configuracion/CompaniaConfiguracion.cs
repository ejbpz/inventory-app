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
    internal class CompaniaConfiguracion : IEntityTypeConfiguration<Compania>
    {
        public void Configure(EntityTypeBuilder<Compania> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Nombre).IsRequired().HasMaxLength(80);
            builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Pais).IsRequired().HasMaxLength(60);
            builder.Property(x => x.Ciudad).IsRequired().HasMaxLength(60);
            builder.Property(x => x.Direccion).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Telefono).IsRequired().HasMaxLength(40);
            builder.Property(x => x.BodegaVentaID).IsRequired();
            builder.Property(x => x.CreadoPorID).IsRequired(false);
            builder.Property(x => x.ActualizadoPorID).IsRequired(false);

            builder.HasOne(x => x.Bodega).WithMany().HasForeignKey(x => x.BodegaVentaID).OnDelete(DeleteBehavior.NoAction);        
            builder.HasOne(x => x.CreadoPor).WithMany().HasForeignKey(x => x.CreadoPorID).OnDelete(DeleteBehavior.NoAction);        
            builder.HasOne(x => x.ActualizadoPor).WithMany().HasForeignKey(x => x.ActualizadoPorID).OnDelete(DeleteBehavior.NoAction);        
        }
    }
}
