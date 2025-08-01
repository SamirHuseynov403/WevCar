using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebCar.Migrations
{
    /// <inheritdoc />
    public partial class addtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvtoParkId",
                table: "Cars",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AvtoPark",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvtoPark", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_AvtoParkId",
                table: "Cars",
                column: "AvtoParkId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AvtoPark_AvtoParkId",
                table: "Cars",
                column: "AvtoParkId",
                principalTable: "AvtoPark",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AvtoPark_AvtoParkId",
                table: "Cars");

            migrationBuilder.DropTable(
                name: "AvtoPark");

            migrationBuilder.DropIndex(
                name: "IX_Cars_AvtoParkId",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "AvtoParkId",
                table: "Cars");
        }
    }
}
