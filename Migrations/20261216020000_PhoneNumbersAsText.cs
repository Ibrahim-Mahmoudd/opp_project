using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using project.Data;

namespace project.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261216020000_PhoneNumbersAsText")]
public partial class PhoneNumbersAsText : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Phone",
            table: "Customer",
            type: "varchar(20)",
            unicode: false,
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<string>(
            name: "Phone",
            table: "Suppliers",
            type: "varchar(20)",
            unicode: false,
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<string>(
            name: "Phone",
            table: "Users",
            type: "varchar(20)",
            unicode: false,
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [Customer] WHERE TRY_CONVERT(int, [Phone]) IS NULL)
                THROW 51020, 'Customer phone values cannot be converted back to integers.', 1;
            IF EXISTS (SELECT 1 FROM [Suppliers] WHERE TRY_CONVERT(int, [Phone]) IS NULL)
                THROW 51021, 'Supplier phone values cannot be converted back to integers.', 1;
            IF EXISTS (SELECT 1 FROM [Users] WHERE TRY_CONVERT(int, [Phone]) IS NULL)
                THROW 51022, 'User phone values cannot be converted back to integers.', 1;
            """);

        migrationBuilder.AlterColumn<int>(
            name: "Phone",
            table: "Customer",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(20)",
            oldUnicode: false,
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<int>(
            name: "Phone",
            table: "Suppliers",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(20)",
            oldUnicode: false,
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<int>(
            name: "Phone",
            table: "Users",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(20)",
            oldUnicode: false,
            oldMaxLength: 20);
    }
}
