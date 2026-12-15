using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using project.Data;

namespace project.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261213160700_AddCustomerAndPurchaseBranches")]
public partial class AddCustomerAndPurchaseBranches : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "B_Id",
            table: "Customer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "B_Id",
            table: "Purchase",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Customer_B_Id",
            table: "Customer",
            column: "B_Id");

        migrationBuilder.CreateIndex(
            name: "IX_Purchase_B_Id",
            table: "Purchase",
            column: "B_Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Customer_Branches",
            table: "Customer",
            column: "B_Id",
            principalTable: "Branches",
            principalColumn: "B_Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Purchase_Branches",
            table: "Purchase",
            column: "B_Id",
            principalTable: "Branches",
            principalColumn: "B_Id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Customer_Branches", table: "Customer");
        migrationBuilder.DropForeignKey(name: "FK_Purchase_Branches", table: "Purchase");
        migrationBuilder.DropIndex(name: "IX_Customer_B_Id", table: "Customer");
        migrationBuilder.DropIndex(name: "IX_Purchase_B_Id", table: "Purchase");
        migrationBuilder.DropColumn(name: "B_Id", table: "Customer");
        migrationBuilder.DropColumn(name: "B_Id", table: "Purchase");
    }
}
