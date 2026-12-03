using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDecoratedOrderReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Orders_DecoratedOrderOrderId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_DecoratedOrderOrderId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DecoratedOrderOrderId",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DecoratedOrderOrderId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DecoratedOrderOrderId",
                table: "Orders",
                column: "DecoratedOrderOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Orders_DecoratedOrderOrderId",
                table: "Orders",
                column: "DecoratedOrderOrderId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }
    }
}
