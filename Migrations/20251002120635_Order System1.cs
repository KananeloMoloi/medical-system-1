
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class OrderSystem1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastUpdated",
                table: "StockItem",
                newName: "LastUpdate");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "StockRequestItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId1",
                table: "StockRequestItem",
                type: "int",
                nullable: true);

            // Delete existing StockItem to avoid FK constraint issues
            migrationBuilder.Sql("DELETE FROM [StockItem]");

            migrationBuilder.AddColumn<int>(
                name: "InventoryItemId",
                table: "StockItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "StockItem",
                type: "nvarchar(max)",
                nullable: true);

            // Delete existing StockAlerts to avoid FK constraint issues
            migrationBuilder.Sql("DELETE FROM [StockAlerts]");

            migrationBuilder.AddColumn<int>(
                name: "InventoryItemId",
                table: "StockAlerts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "StockAlerts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId1",
                table: "StockAlerts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsumableId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inventory_Consumable_ConsumableId",
                        column: x => x.ConsumableId,
                        principalTable: "Consumable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OrderAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecievedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupplierOrderItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierOrderId = table.Column<int>(type: "int", nullable: false),
                    ConsumableId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierOrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierOrderItem_Consumable_ConsumableId",
                        column: x => x.ConsumableId,
                        principalTable: "Consumable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierOrderItem_SupplierOrders_SupplierOrderId",
                        column: x => x.SupplierOrderId,
                        principalTable: "SupplierOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_WardMedicationId1",
                table: "StockRequestItem",
                column: "WardMedicationId1");

            migrationBuilder.CreateIndex(
                name: "IX_StockItem_InventoryItemId",
                table: "StockItem",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAlerts_InventoryItemId",
                table: "StockAlerts",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAlerts_WardMedicationId1",
                table: "StockAlerts",
                column: "WardMedicationId1");

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_ConsumableId",
                table: "Inventory",
                column: "ConsumableId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrderItem_ConsumableId",
                table: "SupplierOrderItem",
                column: "ConsumableId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrderItem_SupplierOrderId",
                table: "SupplierOrderItem",
                column: "SupplierOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAlerts_Inventory_InventoryItemId",
                table: "StockAlerts",
                column: "InventoryItemId",
                principalTable: "Inventory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockAlerts_WardMedication_WardMedicationId1",
                table: "StockAlerts",
                column: "WardMedicationId1",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockItem_Inventory_InventoryItemId",
                table: "StockItem",
                column: "InventoryItemId",
                principalTable: "Inventory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockRequestItem_WardMedication_WardMedicationId1",
                table: "StockRequestItem",
                column: "WardMedicationId1",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockAlerts_Inventory_InventoryItemId",
                table: "StockAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAlerts_WardMedication_WardMedicationId1",
                table: "StockAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_StockItem_Inventory_InventoryItemId",
                table: "StockItem");

            migrationBuilder.DropForeignKey(
                name: "FK_StockRequestItem_WardMedication_WardMedicationId1",
                table: "StockRequestItem");

            migrationBuilder.DropTable(
                name: "Inventory");

            migrationBuilder.DropTable(
                name: "SupplierOrderItem");

            migrationBuilder.DropTable(
                name: "SupplierOrders");

            migrationBuilder.DropIndex(
                name: "IX_StockRequestItem_WardMedicationId1",
                table: "StockRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_StockItem_InventoryItemId",
                table: "StockItem");

            migrationBuilder.DropIndex(
                name: "IX_StockAlerts_InventoryItemId",
                table: "StockAlerts");

            migrationBuilder.DropIndex(
                name: "IX_StockAlerts_WardMedicationId1",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "StockRequestItem");

            migrationBuilder.DropColumn(
                name: "WardMedicationId1",
                table: "StockRequestItem");

            migrationBuilder.DropColumn(
                name: "InventoryItemId",
                table: "StockItem");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "StockItem");

            migrationBuilder.DropColumn(
                name: "InventoryItemId",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "Message",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "WardMedicationId1",
                table: "StockAlerts");

            migrationBuilder.RenameColumn(
                name: "LastUpdate",
                table: "StockItem",
                newName: "LastUpdated");
        }
    }
}
