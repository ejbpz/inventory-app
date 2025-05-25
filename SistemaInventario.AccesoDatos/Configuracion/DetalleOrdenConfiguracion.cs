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
    internal class DetalleOrdenConfiguracion : IEntityTypeConfiguration<DetalleOrden>
    {
        public void Configure(EntityTypeBuilder<DetalleOrden> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.OrdenID).IsRequired();
            builder.Property(x => x.ProductoID).IsRequired();
            builder.Property(x => x.Cantidad).IsRequired();
            builder.Property(x => x.Precio).IsRequired();

            builder.HasOne(x => x.Orden).WithMany().HasForeignKey(x => x.OrdenID).OnDelete(DeleteBehavior.NoAction);        
            builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoID).OnDelete(DeleteBehavior.NoAction);        
        }
    }
}
