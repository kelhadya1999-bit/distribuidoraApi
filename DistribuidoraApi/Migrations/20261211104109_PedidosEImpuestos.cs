using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DistribuidoraApi.Migrations
{
    /// <inheritdoc />
    public partial class PedidosEImpuestos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Proveedores_CodigoProveedor",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CodigoProducto",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_CodigoCliente",
                table: "Clientes");

            migrationBuilder.AddColumn<string>(
                name: "RegimenIva",
                table: "Proveedores",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "General");

            migrationBuilder.AddColumn<string>(
                name: "CodigoIva",
                table: "Productos",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "G");

            migrationBuilder.AddColumn<string>(
                name: "RegimenIva",
                table: "Clientes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "General");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Proveedores_CodigoProveedor",
                table: "Proveedores",
                column: "CodigoProveedor");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Productos_CodigoProducto",
                table: "Productos",
                column: "CodigoProducto");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Clientes_CodigoCliente",
                table: "Clientes",
                column: "CodigoCliente");

            migrationBuilder.CreateTable(
                name: "PedidosCompra",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CodigoProveedor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RegimenIva = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ImporteBruto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImporteDescuento = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BaseImponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CuotaIva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CuotaRecargo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImporteLiquido = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosCompra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidosCompra_Proveedores_CodigoProveedor",
                        column: x => x.CodigoProveedor,
                        principalTable: "Proveedores",
                        principalColumn: "CodigoProveedor",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PedidosVenta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CodigoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RegimenIva = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ImporteBruto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImporteDescuento = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BaseImponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CuotaIva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CuotaRecargo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImporteLiquido = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosVenta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidosVenta_Clientes_CodigoCliente",
                        column: x => x.CodigoCliente,
                        principalTable: "Clientes",
                        principalColumn: "CodigoCliente",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposIva",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoIva = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposIva", x => x.Id);
                    table.UniqueConstraint("AK_TiposIva_CodigoIva", x => x.CodigoIva);
                });

            migrationBuilder.CreateTable(
                name: "PedidosCompraImpuestos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PedidoCompraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoIva = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    BaseImponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CuotaIva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CuotaRecargo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosCompraImpuestos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidosCompraImpuestos_PedidosCompra_PedidoCompraId",
                        column: x => x.PedidoCompraId,
                        principalTable: "PedidosCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PedidosVentaImpuestos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PedidoVentaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoIva = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    BaseImponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CuotaIva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CuotaRecargo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosVentaImpuestos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidosVentaImpuestos_PedidosVenta_PedidoVentaId",
                        column: x => x.PedidoVentaId,
                        principalTable: "PedidosVenta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LineasPedidoCompra",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PedidoCompraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoProducto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeDescuento = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ImporteBruto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImporteDescuento = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BaseImponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CodigoIva = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineasPedidoCompra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineasPedidoCompra_PedidosCompra_PedidoCompraId",
                        column: x => x.PedidoCompraId,
                        principalTable: "PedidosCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LineasPedidoCompra_Productos_CodigoProducto",
                        column: x => x.CodigoProducto,
                        principalTable: "Productos",
                        principalColumn: "CodigoProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LineasPedidoCompra_TiposIva_CodigoIva",
                        column: x => x.CodigoIva,
                        principalTable: "TiposIva",
                        principalColumn: "CodigoIva",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LineasPedidoVenta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PedidoVentaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoProducto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeDescuento = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ImporteBruto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImporteDescuento = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BaseImponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CodigoIva = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineasPedidoVenta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineasPedidoVenta_PedidosVenta_PedidoVentaId",
                        column: x => x.PedidoVentaId,
                        principalTable: "PedidosVenta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LineasPedidoVenta_Productos_CodigoProducto",
                        column: x => x.CodigoProducto,
                        principalTable: "Productos",
                        principalColumn: "CodigoProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LineasPedidoVenta_TiposIva_CodigoIva",
                        column: x => x.CodigoIva,
                        principalTable: "TiposIva",
                        principalColumn: "CodigoIva",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "TiposIva",
                columns: new[] { "Id", "CodigoIva", "Descripcion", "PorcentajeIva", "PorcentajeRecargo" },
                values: new object[,]
                {
                    { new Guid("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e01"), "G", "General", 21m, 5.2m },
                    { new Guid("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e02"), "R", "Reducido", 10m, 1.4m },
                    { new Guid("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e03"), "SR", "Superreducido", 4m, 0.5m },
                    { new Guid("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e04"), "EX", "Exento", 0m, 0m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CodigoIva",
                table: "Productos",
                column: "CodigoIva");

            migrationBuilder.CreateIndex(
                name: "IX_LineasPedidoCompra_CodigoIva",
                table: "LineasPedidoCompra",
                column: "CodigoIva");

            migrationBuilder.CreateIndex(
                name: "IX_LineasPedidoCompra_CodigoProducto",
                table: "LineasPedidoCompra",
                column: "CodigoProducto");

            migrationBuilder.CreateIndex(
                name: "IX_LineasPedidoCompra_PedidoCompraId",
                table: "LineasPedidoCompra",
                column: "PedidoCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_LineasPedidoVenta_CodigoIva",
                table: "LineasPedidoVenta",
                column: "CodigoIva");

            migrationBuilder.CreateIndex(
                name: "IX_LineasPedidoVenta_CodigoProducto",
                table: "LineasPedidoVenta",
                column: "CodigoProducto");

            migrationBuilder.CreateIndex(
                name: "IX_LineasPedidoVenta_PedidoVentaId",
                table: "LineasPedidoVenta",
                column: "PedidoVentaId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosCompra_CodigoProveedor",
                table: "PedidosCompra",
                column: "CodigoProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosCompra_Numero",
                table: "PedidosCompra",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PedidosCompraImpuestos_PedidoCompraId",
                table: "PedidosCompraImpuestos",
                column: "PedidoCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosVenta_CodigoCliente",
                table: "PedidosVenta",
                column: "CodigoCliente");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosVenta_Numero",
                table: "PedidosVenta",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PedidosVentaImpuestos_PedidoVentaId",
                table: "PedidosVentaImpuestos",
                column: "PedidoVentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_TiposIva_CodigoIva",
                table: "Productos",
                column: "CodigoIva",
                principalTable: "TiposIva",
                principalColumn: "CodigoIva",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_TiposIva_CodigoIva",
                table: "Productos");

            migrationBuilder.DropTable(
                name: "LineasPedidoCompra");

            migrationBuilder.DropTable(
                name: "LineasPedidoVenta");

            migrationBuilder.DropTable(
                name: "PedidosCompraImpuestos");

            migrationBuilder.DropTable(
                name: "PedidosVentaImpuestos");

            migrationBuilder.DropTable(
                name: "TiposIva");

            migrationBuilder.DropTable(
                name: "PedidosCompra");

            migrationBuilder.DropTable(
                name: "PedidosVenta");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Proveedores_CodigoProveedor",
                table: "Proveedores");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Productos_CodigoProducto",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CodigoIva",
                table: "Productos");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Clientes_CodigoCliente",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "RegimenIva",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "CodigoIva",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "RegimenIva",
                table: "Clientes");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_CodigoProveedor",
                table: "Proveedores",
                column: "CodigoProveedor",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CodigoProducto",
                table: "Productos",
                column: "CodigoProducto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CodigoCliente",
                table: "Clientes",
                column: "CodigoCliente",
                unique: true);
        }
    }
}
