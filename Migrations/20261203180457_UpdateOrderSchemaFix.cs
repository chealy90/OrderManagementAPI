using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderSchemaFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Orders_OrderId1",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "OrderId1",
                table: "Orders",
                newName: "DecoratedOrderOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_OrderId1",
                table: "Orders",
                newName: "IX_Orders_DecoratedOrderOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Orders_DecoratedOrderOrderId",
                table: "Orders",
                column: "DecoratedOrderOrderId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Orders_DecoratedOrderOrderId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "DecoratedOrderOrderId",
                table: "Orders",
                newName: "OrderId1");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_DecoratedOrderOrderId",
                table: "Orders",
                newName: "IX_Orders_OrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Orders_OrderId1",
                table: "Orders",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }
    }
}
