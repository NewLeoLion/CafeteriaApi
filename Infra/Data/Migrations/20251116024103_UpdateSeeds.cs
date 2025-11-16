using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CafeteriaApi.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/o-close-up-do-cafe-fresco-classico-classico-serviu-na-superficie-escura_1220-5376.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/xicara-de-cappuccino-com-graos-de-cafe-na-mesa_141793-1050.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/bolo-de-chocolate-em-forma-de-coracao-e-cafe_501050-204.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/taca-de-cafe-expresso-dupla-com-pauzinhos-de-canela-e-graos-de-cafe-em-uma-tabua-de-madeira_181624-57625.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/latte-de-cardamomo-com-especiarias_23-2151961965.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/latte-macchiato-leite-de-cafe-preto-espuma-de-leite-expresso_141793-4470.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-premium/vista-de-alto-angulo-do-cafe-na-mesa_1048944-28743502.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/close-up-de-uma-bebida-de-chocolate-espumoso-em-um-copo-em-uma-mesa-de-madeira_181624-28427.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/close-up-cafe-fresco-despejando-vidro_23-2148463965.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImagemUrl",
                value: "https://img.freepik.com/fotos-gratis/um-coquetel-de-cafe-com-gelo-e-sementes-de-cafe-na-mesa-cinza-para-beber-um-coquetel-de-suco_140725-25965.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImagemUrl",
                value: "https://example.com/images/espresso.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagemUrl",
                value: "https://example.com/images/latte.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagemUrl",
                value: "https://example.com/images/cappuccino.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImagemUrl",
                value: "https://example.com/images/americano.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImagemUrl",
                value: "https://example.com/images/mocha.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagemUrl",
                value: "https://example.com/images/macchiato.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImagemUrl",
                value: "https://example.com/images/flatwhite.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagemUrl",
                value: "https://example.com/images/cortado.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImagemUrl",
                value: "https://example.com/images/affogato.jpg");

            migrationBuilder.UpdateData(
                table: "Cafes",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImagemUrl",
                value: "https://example.com/images/irishcoffee.jpg");
        }
    }
}
