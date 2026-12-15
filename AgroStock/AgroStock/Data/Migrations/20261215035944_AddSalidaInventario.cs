using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroStock.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSalidaInventario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Salida",
                columns: table => new
                {
                    IdSalida = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaSalida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuario = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TotalCantidad = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salida", x => x.IdSalida);
                    table.CheckConstraint("CK_Salida_TotalCantidad", "[TotalCantidad] > 0");
                    table.ForeignKey(
                        name: "FK_Salida_Usuario",
                        column: x => x.IdUsuario,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalidaDetalle",
                columns: table => new
                {
                    IdSalidaDetalle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSalida = table.Column<int>(type: "int", nullable: false),
                    IdLote = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    StockAnterior = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    StockPosterior = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalidaDetalle", x => x.IdSalidaDetalle);
                    table.CheckConstraint("CK_SalidaDetalle_Cantidad", "[Cantidad] > 0");
                    table.CheckConstraint("CK_SalidaDetalle_StockAnterior", "[StockAnterior] >= 0");
                    table.CheckConstraint("CK_SalidaDetalle_StockConsistente", "[StockPosterior] = [StockAnterior] - [Cantidad]");
                    table.CheckConstraint("CK_SalidaDetalle_StockPosterior", "[StockPosterior] >= 0");
                    table.ForeignKey(
                        name: "FK_SalidaDetalle_Lote",
                        column: x => x.IdLote,
                        principalTable: "Lote",
                        principalColumn: "IdLote",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalidaDetalle_Salida",
                        column: x => x.IdSalida,
                        principalTable: "Salida",
                        principalColumn: "IdSalida",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Salida_FechaSalida",
                table: "Salida",
                column: "FechaSalida");

            migrationBuilder.CreateIndex(
                name: "IX_Salida_IdUsuario",
                table: "Salida",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_SalidaDetalle_IdLote",
                table: "SalidaDetalle",
                column: "IdLote");

            migrationBuilder.CreateIndex(
                name: "UQ_SalidaDetalle_Salida_Lote",
                table: "SalidaDetalle",
                columns: new[] { "IdSalida", "IdLote" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalidaDetalle");

            migrationBuilder.DropTable(
                name: "Salida");
        }
    }
}
