using project.Models;
using project.Data;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;


namespace project.Services.Implementation;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly PosDbContext _dbContext;

    public InventoryTransactionService(PosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void CreateInventoryTransaction(InventoryTransactionInput input)
    {
        const decimal maximumStock = 999999999999999.999m;
        if (!DateTime.TryParse(input.Created_At, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var createdAt))
        {
            throw new ArgumentException("Enter a valid transaction date and time.");
        }

        using var dbTransaction = _dbContext.Database.BeginTransaction(IsolationLevel.Serializable);
        if (!_dbContext.Branches.Any(branch => branch.B_Id == input.B_Id) ||
            !_dbContext.Products.Any(product => product.P_Id == input.P_Id) ||
            !_dbContext.Users.Any(user => user.User_Id == input.User_Id))
        {
            throw new InvalidOperationException("Select an existing branch, product, and user.");
        }

        var inventory = _dbContext.Inventories
            .SingleOrDefault(item => item.B_Id == input.B_Id && item.P_Id == input.P_Id);
        var previousBalance = inventory?.Quantity ?? 0m;
        var newBalance = previousBalance;
        var quantity = input.Quantity;
        var transactionType = input.Trans_Type;

        switch (input.Trans_Type)
        {
            case "In":
                if (quantity <= 0m)
                {
                    throw new ArgumentOutOfRangeException(nameof(input.Quantity), "Stock-in quantity must be greater than zero.");
                }
                newBalance = previousBalance + quantity;
                break;
            case "Out":
                if (quantity <= 0m)
                {
                    throw new ArgumentOutOfRangeException(nameof(input.Quantity), "Stock-out quantity must be greater than zero.");
                }
                if (inventory == null || inventory.Quantity < quantity)
                {
                    throw new InvalidOperationException("Insufficient stock at the selected branch.");
                }
                newBalance = previousBalance - quantity;
                break;
            case "Adjustment":
                newBalance = quantity;
                var adjustment = newBalance - previousBalance;
                if (adjustment == 0m)
                {
                    throw new InvalidOperationException("The counted stock matches the current balance; no adjustment is needed.");
                }
                quantity = Math.Abs(adjustment);
                transactionType = adjustment > 0m ? "AdjustmentIn" : "AdjustmentOut";
                break;
            default:
                throw new ArgumentException("Choose In, Out, or Adjustment.");
        }

        if (newBalance > maximumStock)
        {
            throw new ArgumentOutOfRangeException(nameof(input.Quantity), "The resulting stock exceeds the supported limit.");
        }

        var lastUpdate = int.Parse(DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        if (inventory == null)
        {
            inventory = new Inventory
            {
                Quantity = newBalance,
                Last_Update = lastUpdate,
                B_Id = input.B_Id,
                P_Id = input.P_Id
            };
            _dbContext.Inventories.Add(inventory);
        }
        else
        {
            inventory.Quantity = newBalance;
            inventory.Last_Update = lastUpdate;
        }

        _dbContext.Inv_Trans.Add(new Inv_Tran
        {
            Trans_Type = transactionType,
            Quantity = quantity,
            Current_Balance = newBalance,
            Reference_Id = input.Reference_Id,
            Created_At = createdAt.ToString("O", CultureInfo.InvariantCulture),
            B_Id = input.B_Id,
            P_Id = input.P_Id,
            User_Id = input.User_Id
        });
        _dbContext.SaveChanges();
        dbTransaction.Commit();
    }

    public List<Inv_Tran> GetAllInventoryTransactions(int? productId = null, int? branchId = null, int? userId = null)
    {
        var transactions = _dbContext.Inv_Trans
            .Include(item => item.B_IdNavigation)
            .Include(item => item.P_IdNavigation)
            .Include(item => item.User)
            .AsQueryable();
        if (productId.HasValue)
        {
            transactions = transactions.Where(item => item.P_Id == productId.Value);
        }
        if (branchId.HasValue)
        {
            transactions = transactions.Where(item => item.B_Id == branchId.Value);
        }
        if (userId.HasValue)
        {
            transactions = transactions.Where(item => item.User_Id == userId.Value);
        }
        return transactions.OrderByDescending(item => item.T_Id).ToList();
    }

    public Inv_Tran? GetInventoryTransactionById(int transactionId)
    {
        return _dbContext.Inv_Trans
            .Include(item => item.B_IdNavigation)
            .Include(item => item.P_IdNavigation)
            .Include(item => item.User)
            .FirstOrDefault(item => item.T_Id == transactionId);
    }

    public List<Inv_Tran> GetInventoryTransactionsByProductId(int productId)
    {
        var transactions = _dbContext.Inv_Trans
            .Where(t => t.P_Id == productId)
            .Include(t => t.B_IdNavigation)
            .Include(t => t.P_IdNavigation)
            .Include(t => t.User)
            .ToList();
        return transactions;
    }

    public List<Inv_Tran> GetInventoryTransactionsByBranchId(int branchId)
    {
        var transactions = _dbContext.Inv_Trans
            .Where(t => t.B_Id == branchId)
            .Include(t => t.B_IdNavigation)
            .Include(t => t.P_IdNavigation)
            .Include(t => t.User)
            .ToList();
        return transactions;
    }    
}
