using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Coopad.Administration.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSaldoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.AddColumn<decimal>(
                name: "SaldoInicial",
                table: "CashFlowProjections",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            /*migrationBuilder.CreateTable(
                name: "SorteoNumeros",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "char(1)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SorteoNumeros", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SorteoNumeros_Numero",
                schema: "dbo",
                table: "SorteoNumeros",
                column: "Numero",
                unique: true);*/
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SorteoNumeros",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "SaldoInicial",
                table: "CashFlowProjections");
        }
    }
}
