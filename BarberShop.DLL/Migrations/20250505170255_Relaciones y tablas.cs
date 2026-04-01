using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberShop.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Relacionesytablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "FotoDelUsuario",
                table: "AspNetUsers",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateTable(
                name: "Barberos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barberos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarberoAsignadoId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CitasSinPagar = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK__Cliente__BarberoAsignado",
                        column: x => x.BarberoAsignadoId,
                        principalTable: "Barberos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Hora = table.Column<TimeSpan>(type: "time", nullable: false),
                    NombreDelCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TelefonoDelCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NombreDelBarbero = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CorteSeleccionadoId = table.Column<int>(type: "int", nullable: false),
                    BarberoAsignadoId = table.Column<int>(type: "int", nullable: false),
                    ClienteAsignadoId = table.Column<int>(type: "int", nullable: false),
                    PrecioTotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Pagado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_Cortes_CorteSeleccionadoId",
                        column: x => x.CorteSeleccionadoId,
                        principalTable: "Cortes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK__Cita__BarberoAsignado",
                        column: x => x.BarberoAsignadoId,
                        principalTable: "Barberos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK__Cita__ClienteAsignado",
                        column: x => x.ClienteAsignadoId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citas_BarberoAsignadoId",
                table: "Citas",
                column: "BarberoAsignadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_ClienteAsignadoId",
                table: "Citas",
                column: "ClienteAsignadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_CorteSeleccionadoId",
                table: "Citas",
                column: "CorteSeleccionadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_BarberoAsignadoId",
                table: "Clientes",
                column: "BarberoAsignadoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Barberos");

            migrationBuilder.DropColumn(
                name: "FotoDelUsuario",
                table: "AspNetUsers");
        }
    }
}
