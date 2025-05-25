using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaInventario.AccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCompaniaMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Companias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    BodegaVentaID = table.Column<int>(type: "int", nullable: false),
                    CreadoPorID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ActualizadoPorID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Companias_AspNetUsers_ActualizadoPorID",
                        column: x => x.ActualizadoPorID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Companias_AspNetUsers_CreadoPorID",
                        column: x => x.CreadoPorID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Companias_Bodegas_BodegaVentaID",
                        column: x => x.BodegaVentaID,
                        principalTable: "Bodegas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Companias_ActualizadoPorID",
                table: "Companias",
                column: "ActualizadoPorID");

            migrationBuilder.CreateIndex(
                name: "IX_Companias_BodegaVentaID",
                table: "Companias",
                column: "BodegaVentaID");

            migrationBuilder.CreateIndex(
                name: "IX_Companias_CreadoPorID",
                table: "Companias",
                column: "CreadoPorID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Companias");
        }
    }
}
