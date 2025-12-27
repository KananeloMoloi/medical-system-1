using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class updateSupplierOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InventoryId",
                table: "SupplierOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StockAlertId",
                table: "SupplierOrderItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrderItem_StockAlertId",
                table: "SupplierOrderItem",
                column: "StockAlertId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierOrderItem_StockAlerts_StockAlertId",
                table: "SupplierOrderItem",
                column: "StockAlertId",
                principalTable: "StockAlerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierOrderItem_StockAlerts_StockAlertId",
                table: "SupplierOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_SupplierOrderItem_StockAlertId",
                table: "SupplierOrderItem");

            migrationBuilder.DropColumn(
                name: "InventoryId",
                table: "SupplierOrders");

            migrationBuilder.DropColumn(
                name: "StockAlertId",
                table: "SupplierOrderItem");
        }
    }
}
