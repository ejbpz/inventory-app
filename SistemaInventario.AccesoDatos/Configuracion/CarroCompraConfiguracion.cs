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
    internal class CarroCompraConfiguracion : IEntityTypeConfiguration<CarroCompra>
    {
        public void Configure(EntityTypeBuilder<CarroCompra> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.UsuarioAplicacionID).IsRequired();
            builder.Property(x => x.ProductoID).IsRequired();
            builder.Property(x => x.Cantidad).IsRequired();

            builder.HasOne(x => x.UsuarioAplicacion).WithMany().HasForeignKey(x => x.UsuarioAplicacionID).OnDelete(DeleteBehavior.NoAction);       
            builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoID).OnDelete(DeleteBehavior.NoAction);        
        }
    }
}
