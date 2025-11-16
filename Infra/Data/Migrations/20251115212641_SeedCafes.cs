using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CafeteriaApi.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedCafes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cafes",
                columns: new[] { "Id", "Descricao", "ImagemUrl", "Nome", "PrecoBase" },
                values: new object[,]
                {
                    { 1, "Café espresso forte e encorpado.", "https://example.com/images/espresso.jpg", "Espresso", 3.50m },
                    { 2, "Leite vaporizado com uma dose de espresso.", "https://example.com/images/latte.jpg", "Latte", 6.00m },
                    { 3, "Espresso com leite e espuma cremosa.", "https://example.com/images/cappuccino.jpg", "Cappuccino", 6.50m },
                    { 4, "Espresso diluído em água quente.", "https://example.com/images/americano.jpg", "Americano", 4.50m },
                    { 5, "Café com chocolate e leite.", "https://example.com/images/mocha.jpg", "Mocha", 7.00m },
                    { 6, "Espresso marcado com uma pequena quantidade de leite.", "https://example.com/images/macchiato.jpg", "Macchiato", 5.00m },
                    { 7, "Espresso com leite texturizado (mais denso que o latte).", "https://example.com/images/flatwhite.jpg", "Flat White", 6.50m },
                    { 8, "Espresso com pequena quantidade de leite para cortar a acidez.", "https://example.com/images/cortado.jpg", "Cortado", 4.75m },
                    { 9, "Sobremesa de sorvete com espresso quente.", "https://example.com/images/affogato.jpg", "Affogato", 8.00m },
                    { 10, "Café com uísque e chantilly (para adultos).", "https://example.com/images/irishcoffee.jpg", "Irish Coffee", 10.00m }
                });

            migrationBuilder.InsertData(
                table: "TamanhosCafe",
                columns: new[] { "Id", "CafeId", "PrecoAdicional", "Tamanho" },
                values: new object[,]
                {
                    { 1, 1, 0.00m, "Pequeno" },
                    { 2, 1, 1.50m, "Médio" },
                    { 3, 1, 2.50m, "Grande" },
                    { 4, 2, 0.00m, "Pequeno" },
                    { 5, 2, 1.50m, "Médio" },
                    { 6, 2, 2.50m, "Grande" },
                    { 7, 3, 0.00m, "Pequeno" },
                    { 8, 3, 1.50m, "Médio" },
                    { 9, 3, 2.50m, "Grande" },
                    { 10, 4, 0.00m, "Pequeno" },
                    { 11, 4, 1.50m, "Médio" },
                    { 12, 4, 2.50m, "Grande" },
                    { 13, 5, 0.00m, "Pequeno" },
                    { 14, 5, 1.50m, "Médio" },
                    { 15, 5, 2.50m, "Grande" },
                    { 16, 6, 0.00m, "Pequeno" },
                    { 17, 6, 1.50m, "Médio" },
                    { 18, 6, 2.50m, "Grande" },
                    { 19, 7, 0.00m, "Pequeno" },
                    { 20, 7, 1.50m, "Médio" },
                    { 21, 7, 2.50m, "Grande" },
                    { 22, 8, 0.00m, "Pequeno" },
                    { 23, 8, 1.50m, "Médio" },
                    { 24, 8, 2.50m, "Grande" },
                    { 25, 9, 0.00m, "Médio" },
                    { 26, 10, 0.00m, "Médio" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "TamanhosCafe",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
