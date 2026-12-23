/*
 Purchase lifecycle stored procedures.
 JSON payload is used for purchase detail collections; all writes are atomic.
*/
CREATE OR ALTER PROCEDURE dbo.usp_Purchase_Create
 @PurchaseDate DATE,@SupplierId INT,@BranchId INT,@DetailsJson NVARCHAR(MAX)
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF @PurchaseDate IS NULL THROW 51200,'A valid purchase date is required.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Suppliers WHERE S_Id=@SupplierId) THROW 51201,'Supplier not found.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId) THROW 51202,'Select an existing branch.',1;
 IF ISJSON(@DetailsJson)<>1 THROW 51203,'Purchase details payload is invalid.',1;
 IF NOT EXISTS(SELECT 1 FROM OPENJSON(@DetailsJson)) THROW 51204,'Add at least one product to the purchase.',1;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @Lines TABLE(ProductId INT,Qty DECIMAL(18,3),Cost INT,Discount INT,Tax INT,LineTotal INT);
  INSERT @Lines
  SELECT ProductId,Qty,Cost,Discount,Tax,
         CONVERT(INT,ROUND(Qty*Cost-Discount+Tax,0))
  FROM OPENJSON(@DetailsJson) WITH
  (ProductId INT '$.Product_P_Id',Qty DECIMAL(18,3) '$.Quantity',
   Cost INT '$.Cost_Price',Discount INT '$.Discount',Tax INT '$.Tax_Amount');
  IF EXISTS(SELECT 1 FROM @Lines WHERE ProductId IS NULL OR Qty<=0 OR Cost<0 OR Discount<0 OR Tax<0 OR Qty IS NULL)
    THROW 51205,'Each detail requires a valid product, positive quantity, and non-negative cost, discount, and tax.',1;
  IF EXISTS(SELECT 1 FROM @Lines l LEFT JOIN dbo.Product p ON p.P_Id=l.ProductId WHERE p.P_Id IS NULL)
    THROW 51206,'A purchase product was not found.',1;
  IF EXISTS(SELECT 1 FROM @Lines WHERE Qty*Cost-Discount+Tax<0)
    THROW 51207,'Discount cannot exceed the item cost.',1;
  DECLARE @Total INT=(SELECT SUM(LineTotal) FROM @Lines);
  DECLARE @NewPurchase TABLE(PurchaseId INT);
  INSERT dbo.Purchase(P_Date,Status,Total_Amount,Paid_Amount,S_Id,B_Id)
  OUTPUT INSERTED.P_Id INTO @NewPurchase(PurchaseId)
  VALUES(@PurchaseDate,'Open',@Total,0,@SupplierId,@BranchId);
  DECLARE @PurchaseId INT=(SELECT TOP(1) PurchaseId FROM @NewPurchase);
  INSERT dbo.Purchase_Details(Quantity,Cost_Price,Discount,Tax_Amount,Line_Total,Purchase_P_Id,Product_P_Id)
  SELECT Qty,Cost,Discount,Tax,LineTotal,@PurchaseId,ProductId FROM @Lines;
  COMMIT;
  SELECT @PurchaseId AS Value;
 END TRY
 BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchase_AddItem
 @PurchaseId INT,@ProductId INT,@Quantity DECIMAL(18,3),@CostPrice INT,@Discount INT,@TaxAmount INT
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  IF @Quantity<=0 OR @CostPrice<0 OR @Discount<0 OR @TaxAmount<0 THROW 51210,'Invalid purchase item values.',1;
  IF @Quantity*@CostPrice-@Discount+@TaxAmount<0 THROW 51211,'Discount cannot exceed the item cost.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Product WHERE P_Id=@ProductId) THROW 51212,'Product not found.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Purchase WITH(UPDLOCK,HOLDLOCK) WHERE P_Id=@PurchaseId AND Status='Open') THROW 51213,'Items can only be added to an open purchase.',1;
  IF EXISTS(SELECT 1 FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId AND Product_P_Id=@ProductId)
   UPDATE dbo.Purchase_Details SET Quantity=Quantity+@Quantity,Cost_Price=@CostPrice,Discount=@Discount,Tax_Amount=@TaxAmount,
    Line_Total=CONVERT(INT,ROUND((Quantity+@Quantity)*@CostPrice-@Discount+@TaxAmount,0))
   WHERE Purchase_P_Id=@PurchaseId AND Product_P_Id=@ProductId;
  ELSE INSERT dbo.Purchase_Details(Quantity,Cost_Price,Discount,Tax_Amount,Line_Total,Purchase_P_Id,Product_P_Id)
   VALUES(@Quantity,@CostPrice,@Discount,@TaxAmount,CONVERT(INT,ROUND(@Quantity*@CostPrice-@Discount+@TaxAmount,0)),@PurchaseId,@ProductId);
  UPDATE dbo.Purchase SET Total_Amount=(SELECT COALESCE(SUM(Line_Total),0) FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId) WHERE P_Id=@PurchaseId;
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchase_RemoveItem @PurchaseId INT,@DetailId INT
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY BEGIN TRAN;
  IF NOT EXISTS(SELECT 1 FROM dbo.Purchase WITH(UPDLOCK,HOLDLOCK) WHERE P_Id=@PurchaseId AND Status='Open') THROW 51220,'Items can only be removed from an open purchase.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Purchase_Details WHERE PD_Id=@DetailId AND Purchase_P_Id=@PurchaseId) THROW 51221,'Purchase item not found.',1;
  DELETE dbo.Purchase_Details WHERE PD_Id=@DetailId AND Purchase_P_Id=@PurchaseId;
  UPDATE dbo.Purchase SET Total_Amount=(SELECT COALESCE(SUM(Line_Total),0) FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId) WHERE P_Id=@PurchaseId;
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchase_CalculateTotal @PurchaseId INT
AS BEGIN SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Purchase WHERE P_Id=@PurchaseId) THROW 51222,'Purchase not found.',1;
 UPDATE dbo.Purchase SET Total_Amount=(SELECT COALESCE(SUM(Line_Total),0) FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId) WHERE P_Id=@PurchaseId;
 SELECT CAST(Total_Amount AS DECIMAL(18,3)) AS Value FROM dbo.Purchase WHERE P_Id=@PurchaseId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchase_Complete @PurchaseId INT
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @BranchId INT,@ManagerId INT,@Status VARCHAR(50);
  SELECT @BranchId=B_Id,@Status=Status FROM dbo.Purchase WITH(UPDLOCK,HOLDLOCK) WHERE P_Id=@PurchaseId;
  IF @@ROWCOUNT=0 THROW 51230,'Purchase not found.',1;
  IF @BranchId IS NULL THROW 51231,'A branch must be selected before completing the purchase.',1;
  IF @Status='Completed' THROW 51232,'Purchase is already completed.',1;
  IF @Status='Cancelled' THROW 51233,'Cannot complete a cancelled purchase.',1;
  SELECT @ManagerId=Manager_Id FROM dbo.Branches WHERE B_Id=@BranchId;
  IF NOT EXISTS(SELECT 1 FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId) THROW 51234,'Purchase has no items.',1;
  DECLARE @Now VARCHAR(50)=CONVERT(VARCHAR(50),SYSDATETIMEOFFSET(),127),@Today INT=CONVERT(INT,CONVERT(CHAR(8),GETDATE(),112));
  DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
   SELECT d.Product_P_Id,SUM(d.Quantity),(SELECT TOP(1) d2.Cost_Price FROM dbo.Purchase_Details d2 WHERE d2.Purchase_P_Id=@PurchaseId AND d2.Product_P_Id=d.Product_P_Id ORDER BY d2.PD_Id DESC) FROM dbo.Purchase_Details d WHERE d.Purchase_P_Id=@PurchaseId GROUP BY d.Product_P_Id;
  DECLARE @ProductId INT,@Qty DECIMAL(18,3),@Cost INT,@Balance DECIMAL(18,3);
  OPEN cur; FETCH NEXT FROM cur INTO @ProductId,@Qty,@Cost;
  WHILE @@FETCH_STATUS=0
  BEGIN
   SELECT @Balance=Quantity FROM dbo.Inventory WITH(UPDLOCK,HOLDLOCK) WHERE B_Id=@BranchId AND P_Id=@ProductId;
   IF @Balance IS NULL
   BEGIN
    SET @Balance=0;
    INSERT dbo.Inventory(Quantity,Last_Update,B_Id,P_Id) VALUES(0,@Today,@BranchId,@ProductId);
   END
   SET @Balance=@Balance+@Qty;
   UPDATE dbo.Inventory SET Quantity=@Balance,Last_Update=@Today WHERE B_Id=@BranchId AND P_Id=@ProductId;
   UPDATE dbo.Product SET Cost_Price=@Cost WHERE P_Id=@ProductId;
   INSERT dbo.Inv_Trans(Trans_Type,Quantity,Current_Balance,Reference_Id,Created_At,B_Id,P_Id,User_Id)
   VALUES('Purchase',@Qty,@Balance,@PurchaseId,@Now,@BranchId,@ProductId,@ManagerId);
   FETCH NEXT FROM cur INTO @ProductId,@Qty,@Cost;
  END
  CLOSE cur; DEALLOCATE cur;
  UPDATE dbo.Purchase SET Status='Completed',
   Total_Amount=(SELECT COALESCE(SUM(Line_Total),0) FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId)
  WHERE P_Id=@PurchaseId;
  COMMIT;
 END TRY BEGIN CATCH IF CURSOR_STATUS('local','cur')>=0 CLOSE cur; IF CURSOR_STATUS('local','cur')>-3 DEALLOCATE cur; IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchase_Cancel @PurchaseId INT
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @BranchId INT,@ManagerId INT,@Status VARCHAR(50);
  SELECT @BranchId=B_Id,@Status=Status FROM dbo.Purchase WITH(UPDLOCK,HOLDLOCK) WHERE P_Id=@PurchaseId;
  IF @@ROWCOUNT=0 THROW 51240,'Purchase not found.',1;
  IF @Status='Cancelled' THROW 51241,'Purchase is already cancelled.',1;
  IF @Status='Completed'
  BEGIN
   IF @BranchId IS NULL THROW 51242,'Completed purchase has no branch assigned.',1;
   SELECT @ManagerId=Manager_Id FROM dbo.Branches WHERE B_Id=@BranchId;
   DECLARE cur2 CURSOR LOCAL FAST_FORWARD FOR
    SELECT Product_P_Id,SUM(Quantity) FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId GROUP BY Product_P_Id;
   DECLARE @ProductId2 INT,@Qty2 DECIMAL(18,3),@Balance2 DECIMAL(18,3);
   OPEN cur2; FETCH NEXT FROM cur2 INTO @ProductId2,@Qty2;
   WHILE @@FETCH_STATUS=0
   BEGIN
    SELECT @Balance2=Quantity FROM dbo.Inventory WITH(UPDLOCK,HOLDLOCK) WHERE B_Id=@BranchId AND P_Id=@ProductId2;
    IF @Balance2 IS NULL OR @Balance2<@Qty2 THROW 51243,'Insufficient inventory quantity to cancel purchase.',1;
    SET @Balance2=@Balance2-@Qty2;
    UPDATE dbo.Inventory SET Quantity=@Balance2,Last_Update=CONVERT(INT,CONVERT(CHAR(8),GETDATE(),112)) WHERE B_Id=@BranchId AND P_Id=@ProductId2;
    INSERT dbo.Inv_Trans(Trans_Type,Quantity,Current_Balance,Reference_Id,Created_At,B_Id,P_Id,User_Id)
    VALUES('CancelPurchase',@Qty2,@Balance2,@PurchaseId,CONVERT(VARCHAR(50),SYSDATETIMEOFFSET(),127),@BranchId,@ProductId2,@ManagerId);
    FETCH NEXT FROM cur2 INTO @ProductId2,@Qty2;
   END
   CLOSE cur2; DEALLOCATE cur2;
  END
  UPDATE dbo.Purchase SET Status='Cancelled' WHERE P_Id=@PurchaseId;
  COMMIT;
 END TRY BEGIN CATCH IF CURSOR_STATUS('local','cur2')>=0 CLOSE cur2; IF CURSOR_STATUS('local','cur2')>-3 DEALLOCATE cur2; IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchase_Get @Id INT=NULL,@SupplierId INT=NULL,@BranchId INT=NULL
AS BEGIN SET NOCOUNT ON;
 IF @BranchId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId) THROW 51250,'Branch not found.',1;
 SELECT * FROM dbo.Purchase WHERE (@Id IS NULL OR P_Id=@Id) AND (@SupplierId IS NULL OR S_Id=@SupplierId) AND (@BranchId IS NULL OR B_Id=@BranchId) ORDER BY P_Date DESC;
END;
GO
