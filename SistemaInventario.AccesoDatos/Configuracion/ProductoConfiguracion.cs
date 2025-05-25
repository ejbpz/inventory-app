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
    internal class ProductoConfiguracion : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.NumeroSerie).HasMaxLength(60).IsRequired();
            builder.Property(x => x.Descripcion).HasMaxLength(60).IsRequired();
            builder.Property(x => x.Precio).IsRequired();
            builder.Property(x => x.Costo).IsRequired();
            builder.Property(x => x.Estado).IsRequired();
            builder.Property(x => x.CategoriaID).IsRequired();
            builder.Property(x => x.MarcaID).IsRequired();
            builder.Property(x => x.ImagenURL).IsRequired(false);
            builder.Property(x => x.PadreID).IsRequired(false);

            // Relaciones
            builder.HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaID).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaID).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Padre).WithMany().HasForeignKey(x => x.PadreID).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
