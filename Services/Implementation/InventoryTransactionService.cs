using System.Globalization;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly PosDbContext _dbContext;

    public InventoryTransactionService(PosDbContext dbContext) => _dbContext = dbContext;

    public void CreateInventoryTransaction(InventoryTransactionInput input)
    {
        if (!DateTime.TryParse(
                input.Created_At,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeLocal,
                out var createdAt))
        {
            throw new ArgumentException("Enter a valid transaction date and time.");
        }

        var createdAtIso = createdAt.ToString("O", CultureInfo.InvariantCulture);

        _dbContext.Database.ExecuteSqlInterpolated($@"
            EXEC dbo.usp_InventoryTransaction_Create
                @Trans_Type={input.Trans_Type},
                @Quantity={input.Quantity},
                @Reference_Id={input.Reference_Id},
                @Created_At={createdAtIso},
                @B_Id={input.B_Id},
                @P_Id={input.P_Id},
                @User_Id={input.User_Id}");
    }

    public List<Inv_Tran> GetAllInventoryTransactions(
        int? productId = null,
        int? branchId = null,
        int? userId = null)
    {
        var rows = _dbContext.Inv_Trans
            .FromSqlInterpolated($@"EXEC dbo.usp_InventoryTransaction_GetAll
                @ProductId={productId}, @BranchId={branchId}, @UserId={userId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    public Inv_Tran? GetInventoryTransactionById(int transactionId)
    {
        var rows = _dbContext.Inv_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_InventoryTransaction_GetById @TransactionId={transactionId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows).FirstOrDefault();
    }

    public List<Inv_Tran> GetInventoryTransactionsByProductId(int productId)
    {
        var rows = _dbContext.Inv_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_InventoryTransaction_GetByProduct @ProductId={productId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    public List<Inv_Tran> GetInventoryTransactionsByBranchId(int branchId)
    {
        var rows = _dbContext.Inv_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_InventoryTransaction_GetByBranch @BranchId={branchId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    // Preserve navigation properties with batched queries (no N+1 loading).
    private List<Inv_Tran> LoadNavigations(List<Inv_Tran> rows)
    {
        if (rows.Count == 0)
            return rows;

        var productIds = rows.Select(x => x.P_Id).Distinct().ToArray();
        var branchIds = rows.Select(x => x.B_Id).Distinct().ToArray();
        var userIds = rows.Select(x => x.User_Id).Distinct().ToArray();

        var products = _dbContext.Products.AsNoTracking()
            .Where(x => productIds.Contains(x.P_Id))
            .ToDictionary(x => x.P_Id);

        var branches = _dbContext.Branches.AsNoTracking()
            .Where(x => branchIds.Contains(x.B_Id))
            .ToDictionary(x => x.B_Id);

        var users = _dbContext.Users.AsNoTracking()
            .Where(x => userIds.Contains(x.User_Id))
            .ToDictionary(x => x.User_Id);

        foreach (var row in rows)
        {
            row.P_IdNavigation = products[row.P_Id];
            row.B_IdNavigation = branches[row.B_Id];
            row.User = users[row.User_Id];
        }

        return rows;
    }
}
