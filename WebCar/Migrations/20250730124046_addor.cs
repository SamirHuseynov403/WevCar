using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebCar.Migrations
{
    /// <inheritdoc />
    public partial class addor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AvtoPark_AvtoParkId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Cars_CarId",
                table: "Order");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Order",
                table: "Order");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AvtoPark",
                table: "AvtoPark");

            migrationBuilder.RenameTable(
                name: "Order",
                newName: "Orders");

            migrationBuilder.RenameTable(
                name: "AvtoPark",
                newName: "AvtoParks");

            migrationBuilder.RenameIndex(
                name: "IX_Order_CarId",
                table: "Orders",
                newName: "IX_Orders_CarId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orders",
                table: "Orders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AvtoParks",
                table: "AvtoParks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AvtoParks_AvtoParkId",
                table: "Cars",
                column: "AvtoParkId",
                principalTable: "AvtoParks",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Cars_CarId",
                table: "Orders",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AvtoParks_AvtoParkId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Cars_CarId",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orders",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AvtoParks",
                table: "AvtoParks");

            migrationBuilder.RenameTable(
                name: "Orders",
                newName: "Order");

            migrationBuilder.RenameTable(
                name: "AvtoParks",
                newName: "AvtoPark");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_CarId",
                table: "Order",
                newName: "IX_Order_CarId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Order",
                table: "Order",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AvtoPark",
                table: "AvtoPark",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AvtoPark_AvtoParkId",
                table: "Cars",
                column: "AvtoParkId",
                principalTable: "AvtoPark",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Cars_CarId",
                table: "Order",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
