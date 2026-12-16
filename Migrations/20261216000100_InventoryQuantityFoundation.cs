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
            IF EXISTS (SELECT 1 FROM [Inv_Trans] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) IS NULL OR TRY_CONVERT(decimal(18,3), [Current_Balance]) IS NULL OR TRY_CONVERT(decimal(18,3), [Current_Balance]) < 0 OR TRY_CONVERT(decimal(18,3), [Quantity]) = 0)
                THROW 51001, 'Inv_Trans contains invalid quantity or balance values. Clean the data before applying this migration.', 1;
            IF EXISTS (SELECT 1 FROM [Inv_Trans] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) < 0 AND [Trans_Type] <> 'Sale')
                THROW 51006, 'Inv_Trans contains negative quantities for transaction types that cannot be safely normalized.', 1;
            UPDATE [Inv_Trans]
            SET [Quantity] = CONVERT(varchar(50), ABS(TRY_CONVERT(decimal(18,3), [Quantity])))
            WHERE [Trans_Type] = 'Sale' AND TRY_CONVERT(decimal(18,3), [Quantity]) < 0;
            IF EXISTS (SELECT 1 FROM [Inv_Trans] WHERE TRY_CONVERT(decimal(18,3), [Quantity]) <= 0)
                THROW 51007, 'Inv_Trans quantity must be positive after legacy sale normalization.', 1;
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
            name: "CK_Inventory_Quantity_NonNegative", table: "Inventory", sql: "[Quantity] >= 0");
        migrationBuilder.AddCheckConstraint(
            name: "CK_Inv_Trans_Quantity_Positive", table: "Inv_Trans", sql: "[Quantity] > 0");
        migrationBuilder.AddCheckConstraint(
            name: "CK_Inv_Trans_Current_Balance_NonNegative", table: "Inv_Trans", sql: "[Current_Balance] >= 0");
        migrationBuilder.AddCheckConstraint(
            name: "CK_Purchase_Details_Quantity_Positive", table: "Purchase_Details", sql: "[Quantity] > 0");
        migrationBuilder.AddCheckConstraint(
            name: "CK_Sale_Details_Quantity_Positive", table: "Sale_Details", sql: "[Quantity] > 0");
        migrationBuilder.AddCheckConstraint(
            name: "CK_Trans_Detail_Quantity_Positive", table: "Trans_Detail", sql: "[Quantity] > 0");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "CK_Inventory_Quantity_NonNegative", table: "Inventory");
        migrationBuilder.DropCheckConstraint(name: "CK_Inv_Trans_Quantity_Positive", table: "Inv_Trans");
        migrationBuilder.DropCheckConstraint(name: "CK_Inv_Trans_Current_Balance_NonNegative", table: "Inv_Trans");
        migrationBuilder.DropCheckConstraint(name: "CK_Purchase_Details_Quantity_Positive", table: "Purchase_Details");
        migrationBuilder.DropCheckConstraint(name: "CK_Sale_Details_Quantity_Positive", table: "Sale_Details");
        migrationBuilder.DropCheckConstraint(name: "CK_Trans_Detail_Quantity_Positive", table: "Trans_Detail");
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
