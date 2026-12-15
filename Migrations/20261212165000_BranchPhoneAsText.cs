using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using project.Data;

namespace project.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261212165000_BranchPhoneAsText")]
public partial class BranchPhoneAsText : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Phone",
            table: "Branches",
            type: "varchar(20)",
            unicode: false,
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "Phone",
            table: "Branches",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(20)",
            oldUnicode: false,
            oldMaxLength: 20);
    }
}
