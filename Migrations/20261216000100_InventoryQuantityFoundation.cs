using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using project.Data;

namespace project.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261216000100_InventoryQuantityFoundation")]
public partial class InventoryQuantityFoundation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Fail before altering data if any existing value cannot be represented safely.
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [Inventory] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) IS NULL OR TRY_CONVERT(decimal(18,3), [Quantity]) < 0)
                THROW 51000, 'Inventory.Quantity contains invalid or negative values. Clean the data before applying this migration.', 1;
            IF EXISTS (SELECT 1 FROM [Inv_Trans] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) IS NULL OR TRY_CONVERT(decimal(18,3), [Quantity]) <= 0 OR TRY_CONVERT(decimal(18,3), [Current_Balance]) IS NULL OR TRY_CONVERT(decimal(18,3), [Current_Balance]) < 0)
                THROW 51001, 'Inv_Trans contains invalid quantity or balance values. Clean the data before applying this migration.', 1;
            IF EXISTS (SELECT 1 FROM [Purchase_Details] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) IS NULL OR TRY_CONVERT(decimal(18,3), [Quantity]) <= 0)
                THROW 51002, 'Purchase_Details.Quantity contains invalid values.', 1;
            IF EXISTS (SELECT 1 FROM [Sale_Details] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) IS NULL OR TRY_CONVERT(decimal(18,3), [Quantity]) <= 0)
                THROW 51003, 'Sale_Details.Quantity contains invalid values.', 1;
            IF EXISTS (SELECT 1 FROM [Trans_Detail] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) IS NULL OR TRY_CONVERT(decimal(18,3), [Quantity]) <= 0)
                THROW 51004, 'Trans_Detail.Quantity contains invalid values.', 1;
            IF EXISTS (SELECT 1 FROM [Inventory] GROUP BY [B_Id], [P_Id] HAVING COUNT_BIG(*) > 1)
                THROW 51005, 'Inventory contains duplicate rows for the same branch and product. Resolve duplicates before applying this migration.', 1;
            """);

        migrationBuilder.AlterColumn<decimal>(
            name: "Quantity", table: "Inventory", type: "decimal(18,3)", precision: 18, scale: 3,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(50)", oldMaxLength: 50, oldUnicode: false);

        migrationBuilder.AlterColumn<decimal>(
            name: "Quantity", table: "Inv_Trans", type: "decimal(18,3)", precision: 18, scale: 3,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(50)", oldMaxLength: 50, oldUnicode: false);
        migrationBuilder.AlterColumn<decimal>(
            name: "Current_Balance", table: "Inv_Trans", type: "decimal(18,3)", precision: 18, scale: 3,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(50)", oldMaxLength: 50, oldUnicode: false);

        migrationBuilder.AlterColumn<decimal>(
            name: "Quantity", table: "Purchase_Details", type: "decimal(18,3)", precision: 18, scale: 3,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(50)", oldMaxLength: 50, oldUnicode: false);
        migrationBuilder.AlterColumn<decimal>(
            name: "Quantity", table: "Sale_Details", type: "decimal(18,3)", precision: 18, scale: 3,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(50)", oldMaxLength: 50, oldUnicode: false);
        migrationBuilder.AlterColumn<decimal>(
            name: "Quantity", table: "Trans_Detail", type: "decimal(18,3)", precision: 18, scale: 3,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(50)", oldMaxLength: 50, oldUnicode: false);

        migrationBuilder.CreateIndex(
            name: "UX_Inventory_B_Id_P_Id",
            table: "Inventory",
            columns: new[] { "B_Id", "P_Id" },
            unique: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Inventory_Quantity_NonNegative",
            table: "Inventory",
            sql: "[Quantity] >= 0");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "CK_Inventory_Quantity_NonNegative", table: "Inventory");
        migrationBuilder.DropIndex(name: "UX_Inventory_B_Id_P_Id", table: "Inventory");

        migrationBuilder.AlterColumn<string>(
            name: "Quantity", table: "Inventory", type: "varchar(50)", unicode: false, maxLength: 50,
            nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<string>(
            name: "Quantity", table: "Inv_Trans", type: "varchar(50)", unicode: false, maxLength: 50,
            nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<string>(
            name: "Current_Balance", table: "Inv_Trans", type: "varchar(50)", unicode: false, maxLength: 50,
            nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<string>(
            name: "Quantity", table: "Purchase_Details", type: "varchar(50)", unicode: false, maxLength: 50,
            nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<string>(
            name: "Quantity", table: "Sale_Details", type: "varchar(50)", unicode: false, maxLength: 50,
            nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<string>(
            name: "Quantity", table: "Trans_Detail", type: "varchar(50)", unicode: false, maxLength: 50,
            nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
    }
}
