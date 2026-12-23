/*
 Sales lifecycle stored procedures.
 Completed sales deduct stock and create matching inventory movements atomically.
*/
CREATE OR ALTER PROCEDURE dbo.usp_Sale_Create
 @SaleDate DATE,@CustomerId INT,@UserId INT,@BranchId INT,@DetailsJson NVARCHAR(MAX)
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF @SaleDate IS NULL THROW 51300,'A valid sale date is required.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Customer WHERE C_Id=@CustomerId) OR NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId)
  THROW 51301,'Select an existing customer and branch.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Users u JOIN dbo.Roles r ON r.R_Id=u.R_Id WHERE u.User_Id=@UserId AND u.B_Id=@BranchId AND UPPER(r.R_Name)='CASHIER')
  THROW 51302,'Select a cashier assigned to the selected branch.',1;
 IF ISJSON(@DetailsJson)<>1 OR NOT EXISTS(SELECT 1 FROM OPENJSON(@DetailsJson))
  THROW 51303,'Add at least one product to the sale.',1;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @Lines TABLE(ProductId INT,Qty DECIMAL(18,3),UnitPrice INT,Tax INT,LineTotal INT);
  INSERT @Lines
  SELECT j.ProductId,j.Qty,p.Selling_Price,
   CONVERT(INT,ROUND(p.Selling_Price*j.Qty*p.Tax_Rate/100.0,0)),
   CONVERT(INT,ROUND(p.Selling_Price*j.Qty + p.Selling_Price*j.Qty*p.Tax_Rate/100.0,0))
  FROM OPENJSON(@DetailsJson) WITH(ProductId INT '$.P_Id',Qty DECIMAL(18,3) '$.Quantity') j
  JOIN dbo.Product p ON p.P_Id=j.ProductId;
  IF EXISTS(SELECT 1 FROM OPENJSON(@DetailsJson) WITH(ProductId INT '$.P_Id',Qty DECIMAL(18,3) '$.Quantity') WHERE ProductId IS NULL OR Qty IS NULL OR Qty<=0)
   THROW 51304,'Each sale item must have a valid product and positive quantity.',1;
  IF (SELECT COUNT(*) FROM @Lines)<>(SELECT COUNT(*) FROM OPENJSON(@DetailsJson))
   THROW 51305,'One or more sale products were not found.',1;
  IF EXISTS(SELECT 1 FROM OPENJSON(@DetailsJson) WITH(ProductId INT '$.P_Id') j JOIN dbo.Product p ON p.P_Id=j.ProductId WHERE p.Selling_Price<0 OR p.Tax_Rate<0)
   THROW 51306,'A sale product has an invalid price or tax rate.',1;
  DECLARE @Subtotal INT=(SELECT CONVERT(INT,ROUND(SUM(UnitPrice*Qty),0)) FROM @Lines),
          @TaxTotal INT=(SELECT SUM(Tax) FROM @Lines),
          @GrandTotal INT=(SELECT SUM(LineTotal) FROM @Lines);
  DECLARE @NewSale TABLE(SaleId INT);
  INSERT dbo.Sales(Sale_Date,Status,Sub_Total,Discount,Tax_Amount,Grand_Total,C_Id,User_Id,B_Id)
  OUTPUT INSERTED.S_Id INTO @NewSale(SaleId)
  VALUES(@SaleDate,'Open',@Subtotal,0,@TaxTotal,@GrandTotal,@CustomerId,@UserId,@BranchId);
  DECLARE @SaleId INT=(SELECT TOP(1) SaleId FROM @NewSale);
  INSERT dbo.Sale_Details(Quantity,Unit_Price,Discount,Tax_Amount,Line_Total,S_Id,P_Id)
  SELECT Qty,UnitPrice,0,Tax,LineTotal,@SaleId,ProductId FROM @Lines;
  COMMIT;
  SELECT @SaleId AS Value;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_AddItem @SaleId INT,@ProductId INT,@Quantity DECIMAL(18,3)
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY BEGIN TRAN;
  IF @Quantity<=0 THROW 51310,'Quantity must be greater than zero.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Sales WITH(UPDLOCK,HOLDLOCK) WHERE S_Id=@SaleId AND Status='Open') THROW 51311,'Items can only be added to an open sale.',1;
  DECLARE @Price INT,@Rate INT;
  SELECT @Price=Selling_Price,@Rate=Tax_Rate FROM dbo.Product WHERE P_Id=@ProductId;
  IF @Price IS NULL THROW 51312,'Product not found.',1;
  IF @Price<0 OR @Rate<0 THROW 51313,'Product has an invalid price or tax rate.',1;
  DECLARE @Tax INT=CONVERT(INT,ROUND(@Price*@Quantity*@Rate/100.0,0));
  INSERT dbo.Sale_Details(Quantity,Unit_Price,Discount,Tax_Amount,Line_Total,S_Id,P_Id)
  VALUES(@Quantity,@Price,0,@Tax,CONVERT(INT,ROUND(@Price*@Quantity+@Tax,0)),@SaleId,@ProductId);
  EXEC dbo.usp_Sale_RecalculateTotals @SaleId;
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_RemoveItem @SaleId INT,@DetailId INT
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY BEGIN TRAN;
  IF NOT EXISTS(SELECT 1 FROM dbo.Sales WITH(UPDLOCK,HOLDLOCK) WHERE S_Id=@SaleId AND Status='Open') THROW 51320,'Items can only be removed from an open sale.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Sale_Details WHERE SD_Id=@DetailId AND S_Id=@SaleId) THROW 51321,'Sale item not found.',1;
  DELETE dbo.Sale_Details WHERE SD_Id=@DetailId AND S_Id=@SaleId;
  EXEC dbo.usp_Sale_RecalculateTotals @SaleId;
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_CalculateLineTotal @DetailId INT
AS BEGIN SET NOCOUNT ON;
 UPDATE dbo.Sale_Details SET Line_Total=CONVERT(INT,ROUND(Unit_Price*Quantity-Discount+Tax_Amount,0)) WHERE SD_Id=@DetailId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_RecalculateTotals @SaleId INT
AS
BEGIN SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Sales WHERE S_Id=@SaleId) THROW 51322,'Sale not found.',1;
 UPDATE dbo.Sales SET
  Sub_Total=CONVERT(INT,ROUND((SELECT COALESCE(SUM(Unit_Price*Quantity),0) FROM dbo.Sale_Details WHERE S_Id=@SaleId),0)),
  Discount=(SELECT COALESCE(SUM(Discount),0) FROM dbo.Sale_Details WHERE S_Id=@SaleId),
  Tax_Amount=(SELECT COALESCE(SUM(Tax_Amount),0) FROM dbo.Sale_Details WHERE S_Id=@SaleId),
  Grand_Total=(SELECT COALESCE(SUM(Line_Total),0) FROM dbo.Sale_Details WHERE S_Id=@SaleId)
 WHERE S_Id=@SaleId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_Cancel @SaleId INT
AS
BEGIN SET NOCOUNT ON;
 DECLARE @Status VARCHAR(50);
 SELECT @Status=Status FROM dbo.Sales WHERE S_Id=@SaleId;
 IF @Status IS NULL THROW 51330,'Sale not found.',1;
 IF @Status<>'Open' THROW 51331,'Only an open sale can be cancelled. A completed sale requires a stock-reversal workflow.',1;
 UPDATE dbo.Sales SET Status='Cancelled' WHERE S_Id=@SaleId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_Complete @SaleId INT
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @BranchId INT,@UserId INT,@Status VARCHAR(50);
  SELECT @BranchId=B_Id,@UserId=User_Id,@Status=Status FROM dbo.Sales WITH(UPDLOCK,HOLDLOCK) WHERE S_Id=@SaleId;
  IF @@ROWCOUNT=0 THROW 51340,'Sale not found.',1;
  IF @Status<>'Open' THROW 51341,'Only an open sale can be completed.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Sale_Details WHERE S_Id=@SaleId) THROW 51342,'A sale must contain at least one item before it can be completed.',1;
  DECLARE @Items TABLE(ProductId INT PRIMARY KEY,Qty DECIMAL(18,3));
  INSERT @Items SELECT P_Id,SUM(Quantity) FROM dbo.Sale_Details WHERE S_Id=@SaleId GROUP BY P_Id;
  IF EXISTS(SELECT 1 FROM @Items i LEFT JOIN dbo.Inventory inv WITH(UPDLOCK,HOLDLOCK) ON inv.B_Id=@BranchId AND inv.P_Id=i.ProductId WHERE inv.Inv_Id IS NULL OR inv.Quantity<i.Qty)
   THROW 51343,'Insufficient stock for one or more sale products at this branch.',1;
  DECLARE @Today INT=CONVERT(INT,CONVERT(CHAR(8),GETDATE(),112)),@Now VARCHAR(50)=CONVERT(VARCHAR(50),SYSDATETIMEOFFSET(),127);
  UPDATE inv SET Quantity=inv.Quantity-i.Qty,Last_Update=@Today
  FROM dbo.Inventory inv JOIN @Items i ON i.ProductId=inv.P_Id WHERE inv.B_Id=@BranchId;
  INSERT dbo.Inv_Trans(Trans_Type,Quantity,Current_Balance,Reference_Id,Created_At,B_Id,P_Id,User_Id)
  SELECT 'Sale',i.Qty,inv.Quantity,@SaleId,@Now,@BranchId,i.ProductId,@UserId
  FROM @Items i JOIN dbo.Inventory inv ON inv.B_Id=@BranchId AND inv.P_Id=i.ProductId;
  EXEC dbo.usp_Sale_RecalculateTotals @SaleId;
  UPDATE dbo.Sales SET Status='Completed' WHERE S_Id=@SaleId;
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sale_Get
 @Id INT=NULL,@BranchId INT=NULL,@StartDate DATE=NULL,@EndDate DATE=NULL
AS BEGIN SET NOCOUNT ON;
 SELECT * FROM dbo.Sales
 WHERE (@Id IS NULL OR S_Id=@Id) AND (@BranchId IS NULL OR B_Id=@BranchId)
 AND (@StartDate IS NULL OR Sale_Date>=@StartDate) AND (@EndDate IS NULL OR Sale_Date<=@EndDate)
 ORDER BY Sale_Date DESC;
END;
GO
