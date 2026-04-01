using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberShop.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Addingtheauditentityclass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Created_By",
                table: "Cortes",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Creation_Date",
                table: "Cortes",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "Is_Deleted",
                table: "Cortes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "Modification_Date",
                table: "Cortes",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Clientes",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Created_By",
                table: "Clientes",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Creation_Date",
                table: "Clientes",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "Is_Deleted",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "Modification_Date",
                table: "Clientes",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "Created_By",
                table: "Citas",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Creation_Date",
                table: "Citas",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "Is_Deleted",
                table: "Citas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "Modification_Date",
                table: "Citas",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Barberos",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Created_By",
                table: "Barberos",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Creation_Date",
                table: "Barberos",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "Is_Deleted",
                table: "Barberos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "Modification_Date",
                table: "Barberos",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_UserId",
                table: "Clientes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Barberos_UserId",
                table: "Barberos",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Barberos_AspNetUsers_UserId",
                table: "Barberos",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_AspNetUsers_UserId",
                table: "Clientes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Barberos_AspNetUsers_UserId",
                table: "Barberos");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_AspNetUsers_UserId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_UserId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Barberos_UserId",
                table: "Barberos");

            migrationBuilder.DropColumn(
                name: "Created_By",
                table: "Cortes");

            migrationBuilder.DropColumn(
                name: "Creation_Date",
                table: "Cortes");

            migrationBuilder.DropColumn(
                name: "Is_Deleted",
                table: "Cortes");

            migrationBuilder.DropColumn(
                name: "Modification_Date",
                table: "Cortes");

            migrationBuilder.DropColumn(
                name: "Created_By",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Creation_Date",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Is_Deleted",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Modification_Date",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Created_By",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Creation_Date",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Is_Deleted",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Modification_Date",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Created_By",
                table: "Barberos");

            migrationBuilder.DropColumn(
                name: "Creation_Date",
                table: "Barberos");

            migrationBuilder.DropColumn(
                name: "Is_Deleted",
                table: "Barberos");

            migrationBuilder.DropColumn(
                name: "Modification_Date",
                table: "Barberos");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Barberos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
