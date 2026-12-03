using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DistribuidoraApi.Migrations
{
    /// <inheritdoc />
    public partial class NifCifUnico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NifCif",
                table: "Proveedores",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "NifCif",
                table: "Clientes",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_NifCif",
                table: "Proveedores",
                column: "NifCif",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_NifCif",
                table: "Clientes",
                column: "NifCif",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Proveedores_NifCif",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_NifCif",
                table: "Clientes");

            migrationBuilder.AlterColumn<string>(
                name: "NifCif",
                table: "Proveedores",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(9)",
                oldMaxLength: 9);

            migrationBuilder.AlterColumn<string>(
                name: "NifCif",
                table: "Clientes",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(9)",
                oldMaxLength: 9);
        }
    }
}
