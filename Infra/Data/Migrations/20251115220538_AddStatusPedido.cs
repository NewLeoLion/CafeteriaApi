using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CafeteriaApi.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusPedidoId",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "StatusPedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusPedidos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "StatusPedidos",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Pedido criado, aguardando pagamento", "AGUARDANDO_PAGAMENTO" },
                    { 2, "Pagamento confirmado, pedido em preparação", "EM_PREPARACAO" },
                    { 3, "Pedido enviado para entrega", "ENVIADO" },
                    { 4, "Pedido entregue com sucesso", "CONCLUIDO" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_StatusPedidoId",
                table: "Pedidos",
                column: "StatusPedidoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_StatusPedidos_StatusPedidoId",
                table: "Pedidos",
                column: "StatusPedidoId",
                principalTable: "StatusPedidos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_StatusPedidos_StatusPedidoId",
                table: "Pedidos");

            migrationBuilder.DropTable(
                name: "StatusPedidos");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_StatusPedidoId",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "StatusPedidoId",
                table: "Pedidos");
        }
    }
}
