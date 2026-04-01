using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberShop.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Agregandolatablacortes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cortes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreDelCorte = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FotoDelCorte = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PrecioDelCorte = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cortes", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cortes");
        }
    }
}
