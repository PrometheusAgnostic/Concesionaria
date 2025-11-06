using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Practica6MVC.Migrations
{
    /// <inheritdoc />
    public partial class m2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_DetallesCliente_DetalleClienteId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_DetalleClienteId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "DetalleClienteId",
                table: "Clientes");

            migrationBuilder.AddColumn<int>(
                name: "ClienteId",
                table: "DetallesCliente",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCliente_ClienteId",
                table: "DetallesCliente",
                column: "ClienteId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesCliente_Clientes_ClienteId",
                table: "DetallesCliente",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesCliente_Clientes_ClienteId",
                table: "DetallesCliente");

            migrationBuilder.DropIndex(
                name: "IX_DetallesCliente_ClienteId",
                table: "DetallesCliente");

            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "DetallesCliente");

            migrationBuilder.AddColumn<int>(
                name: "DetalleClienteId",
                table: "Clientes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_DetalleClienteId",
                table: "Clientes",
                column: "DetalleClienteId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_DetallesCliente_DetalleClienteId",
                table: "Clientes",
                column: "DetalleClienteId",
                principalTable: "DetallesCliente",
                principalColumn: "DetalleClienteId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
