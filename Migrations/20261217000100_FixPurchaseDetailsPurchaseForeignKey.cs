using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using project.Data;

namespace project.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261217000100_FixPurchaseDetailsPurchaseForeignKey")]
public partial class FixPurchaseDetailsPurchaseForeignKey : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Purchase_Details_Purchase",
            table: "Purchase_Details");

        migrationBuilder.AddForeignKey(
            name: "FK_Purchase_Details_Purchase",
            table: "Purchase_Details",
            column: "Purchase_P_Id",
            principalTable: "Purchase",
            principalColumn: "P_Id",
            onDelete: ReferentialAction.NoAction);

        migrationBuilder.CreateIndex(
            name: "IX_Purchase_Details_Purchase_P_Id",
            table: "Purchase_Details",
            column: "Purchase_P_Id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Purchase_Details_Purchase_P_Id",
            table: "Purchase_Details");

        migrationBuilder.DropForeignKey(
            name: "FK_Purchase_Details_Purchase",
            table: "Purchase_Details");

        migrationBuilder.AddForeignKey(
            name: "FK_Purchase_Details_Purchase",
            table: "Purchase_Details",
            column: "Product_P_Id",
            principalTable: "Purchase",
            principalColumn: "P_Id",
            onDelete: ReferentialAction.NoAction);
    }
}
