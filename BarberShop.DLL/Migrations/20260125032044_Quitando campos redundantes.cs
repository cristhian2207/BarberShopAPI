using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberShop.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Quitandocamposredundantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreDelBarbero",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "NombreDelCliente",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "TelefonoDelCliente",
                table: "Citas");

            migrationBuilder.RenameColumn(
                name: "PrecioDelCorte",
                table: "Cortes",
                newName: "Precio");

            migrationBuilder.RenameColumn(
                name: "NombreDelCorte",
                table: "Cortes",
                newName: "Tipo");

            migrationBuilder.RenameColumn(
                name: "FotoDelCorte",
                table: "Cortes",
                newName: "Foto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Tipo",
                table: "Cortes",
                newName: "NombreDelCorte");

            migrationBuilder.RenameColumn(
                name: "Precio",
                table: "Cortes",
                newName: "PrecioDelCorte");

            migrationBuilder.RenameColumn(
                name: "Foto",
                table: "Cortes",
                newName: "FotoDelCorte");

            migrationBuilder.AddColumn<string>(
                name: "NombreDelBarbero",
                table: "Citas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NombreDelCliente",
                table: "Citas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TelefonoDelCliente",
                table: "Citas",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }
    }
}
