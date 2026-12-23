# SQL Server Stored Procedures

This folder contains the SQL Server procedures used by the C# service implementations.

## Deployment order

Run these scripts against the POS database, in this order:

1. `01_Inventory.sql`
2. `02_InventoryTransactions.sql`
3. `03_MasterData.sql`
4. `04_Purchase.sql`
5. `05_Sales.sql`
6. `06_StockTransfers.sql`
7. `07_Payment.sql`

Run each complete file in SSMS or Azure Data Studio. The scripts use `CREATE OR ALTER PROCEDURE` and can be re-run safely after deployment.

## What was moved

- Inventory queries and stock movement creation.
- Branch, category, customer, product, supplier, role, and user service operations.
- Purchase creation, line management, total calculation, completion, cancellation, and reads.
- Sale creation, line management, total calculation, completion, cancellation, and reads.
- Stock transfer creation, line management, approval, cancellation, and reads.
- Payment list, details, creation, deletion, and sales lookup used by the payment controller.

## Important behavior

- Purchase, sale, and transfer detail collections are passed as JSON and parsed by SQL Server using `OPENJSON`.
- Stock-changing operations use SQL transactions and locking so inventory balances and movement logs are committed together.
- A completed sale cannot be cancelled by the current cancellation procedure. A completed-sale reversal must restore stock and create reversal movements; the old implementation changed only the status and could leave stock inconsistent.
- A stock transfer's `From_B_Id` references a **Purchase** record, not a Branch. Source-branch filtering resolves the branch through `Purchase.B_Id`.
- Deleting records still referenced by historical or transactional rows is rejected by existing foreign-key constraints.
- The existing table schema, model property types, and controller interfaces were not intentionally changed.

## Validation checklist

After running the scripts:

1. Build the .NET project.
2. Verify all six SQL files execute without errors.
3. Test master-data CRUD and FK-protected deletes.
4. Test inventory In, Out, Adjustment, insufficient stock, and concurrent updates.
5. Test purchase Open -> Completed -> Cancelled flows.
6. Test sale Open -> Completed, insufficient stock, and cancellation rules.
7. Test transfers between two different branches, including duplicate product lines and insufficient source stock.
8. Test payment creation against missing sales, amounts below the sale total, and valid payment methods.
9. Confirm every stock operation creates the expected `Inv_Trans` rows and balances.

The repository changes have not been executed against a live SQL Server instance in this development session. Complete the validation checklist before merging.
