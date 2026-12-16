using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using project.Data;

namespace project.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261217000000_AutoIncrementAllIds")]
public partial class AutoIncrementAllIds : Migration
{
    private static readonly (string Table, string Column)[] GeneratedKeys =
    {
        ("Branches", "B_Id"),
        ("Categories", "C_Id"),
        ("Customer", "C_Id"),
        ("Inv_Trans", "T_Id"),
        ("Inventory", "Inv_Id"),
        ("Payment", "Pay_Id"),
        ("Product", "P_Id"),
        ("Purchase", "P_Id"),
        ("Purchase_Details", "PD_Id"),
        ("Roles", "R_Id"),
        ("Sales", "S_Id"),
        ("Sale_Details", "SD_Id"),
        ("Stock_Trans", "Trans_Id"),
        ("Suppliers", "S_Id"),
        ("Trans_Detail", "TD_Id"),
        ("Users", "User_Id")
    };

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var (table, column) in GeneratedKeys)
        {
            var sequence = $"Seq_{table}_{column}";
            var constraint = $"DF_{table}_{column}_Sequence";
            migrationBuilder.Sql($"""
                DECLARE @startWith int;
                SELECT @startWith = CONVERT(int, ISNULL(MAX(CONVERT(bigint, [{column}])), 0) + 1)
                FROM [dbo].[{table}];

                DECLARE @createSequence nvarchar(max) =
                    N'CREATE SEQUENCE [dbo].[{sequence}] AS int START WITH '
                    + CONVERT(nvarchar(20), @startWith)
                    + N' INCREMENT BY 1;';
                EXEC sys.sp_executesql @createSequence;

                ALTER TABLE [dbo].[{table}]
                ADD CONSTRAINT [{constraint}]
                DEFAULT (NEXT VALUE FOR [dbo].[{sequence}]) FOR [{column}];
                """);
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var (table, column) in GeneratedKeys)
        {
            var sequence = $"Seq_{table}_{column}";
            var constraint = $"DF_{table}_{column}_Sequence";
            migrationBuilder.Sql($"""
                ALTER TABLE [dbo].[{table}] DROP CONSTRAINT [{constraint}];
                DROP SEQUENCE [dbo].[{sequence}];
                """);
        }
    }
}
