/*
 Stock transfer lifecycle.
 From_B_Id references Purchase.P_Id (not Branch.B_Id); source branch is Purchase.B_Id.
*/
CREATE OR ALTER PROCEDURE dbo.usp_StockTransfer_Create
 @TransferDate DATE,@SourcePurchaseId INT,@DestinationBranchId INT,@DetailsJson NVARCHAR(MAX)
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF @TransferDate IS NULL THROW 51400,'A valid transfer date is required.',1;
 IF ISJSON(@DetailsJson)<>1 OR NOT EXISTS(SELECT 1 FROM OPENJSON(@DetailsJson)) THROW 51401,'Add at least one valid product with a quantity greater than zero.',1;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @SourceBranchId INT,@PurchaseStatus VARCHAR(50);
  SELECT @SourceBranchId=B_Id,@PurchaseStatus=Status FROM dbo.Purchase WITH(UPDLOCK,HOLDLOCK) WHERE P_Id=@SourcePurchaseId;
  IF @@ROWCOUNT=0 THROW 51402,'Source purchase not found.',1;
  IF @PurchaseStatus<>'Completed' THROW 51403,'A stock transfer can only use a completed purchase.',1;
  IF @SourceBranchId IS NULL THROW 51404,'Source purchase has no branch assigned.',1;
  IF @SourceBranchId=@DestinationBranchId THROW 51405,'Source and destination branches must be different.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@DestinationBranchId) THROW 51406,'Destination branch not found.',1;
  DECLARE @Items TABLE(ProductId INT,Qty DECIMAL(18,3),UnitCost INT);
  INSERT @Items
  SELECT j.ProductId,j.Qty,pd.Cost_Price
  FROM OPENJSON(@DetailsJson) WITH(ProductId INT '$.P_Id',Qty DECIMAL(18,3) '$.Quantity') j
  CROSS APPLY (SELECT TOP(1) Cost_Price FROM dbo.Purchase_Details pd WHERE pd.Purchase_P_Id=@SourcePurchaseId AND pd.Product_P_Id=j.ProductId ORDER BY pd.PD_Id) pd;
  IF EXISTS(SELECT 1 FROM OPENJSON(@DetailsJson) WITH(ProductId INT '$.P_Id',Qty DECIMAL(18,3) '$.Quantity') WHERE ProductId IS NULL OR Qty IS NULL OR Qty<=0)
   THROW 51407,'Every transfer item must have a valid product and positive quantity.',1;
  IF (SELECT COUNT(*) FROM @Items)<>(SELECT COUNT(*) FROM OPENJSON(@DetailsJson))
   THROW 51408,'Every transfer product must be included in the source purchase.',1;
  IF EXISTS(SELECT 1 FROM (SELECT ProductId,SUM(Qty) AS TotalQty FROM @Items GROUP BY ProductId) i LEFT JOIN dbo.Inventory inv ON inv.B_Id=@SourceBranchId AND inv.P_Id=i.ProductId WHERE inv.Inv_Id IS NULL OR inv.Quantity<i.TotalQty)
   THROW 51409,'Insufficient source-branch stock for one or more products.',1;
  DECLARE @NewTransfer TABLE(TransferId INT);
  INSERT dbo.Stock_Trans(Trans_Date,Status,From_B_Id,To_B_Id)
  OUTPUT INSERTED.Trans_Id INTO @NewTransfer(TransferId)
  VALUES(@TransferDate,'Pending',@SourcePurchaseId,@DestinationBranchId);
  DECLARE @TransferId INT=(SELECT TOP(1) TransferId FROM @NewTransfer);
  INSERT dbo.Trans_Detail(Quantity,Unit_Cost,Trans_Id,P_Id)
  SELECT Qty,UnitCost,@TransferId,ProductId FROM @Items;
  COMMIT;
  SELECT @TransferId AS Value;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_StockTransfer_AddItem @TransferId INT,@ProductId INT,@Quantity DECIMAL(18,3)
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY BEGIN TRAN;
  IF @Quantity<=0 THROW 51410,'Quantity must be greater than zero.',1;
  DECLARE @PurchaseId INT,@SourceBranchId INT,@Status VARCHAR(50),@UnitCost INT,@Available DECIMAL(18,3),@Already DECIMAL(18,3);
  SELECT @PurchaseId=t.From_B_Id,@SourceBranchId=p.B_Id,@Status=t.Status
  FROM dbo.Stock_Trans t WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Purchase p ON p.P_Id=t.From_B_Id WHERE t.Trans_Id=@TransferId;
  IF @PurchaseId IS NULL THROW 51411,'Stock transfer not found.',1;
  IF @Status<>'Pending' THROW 51412,'Items can only be added to a pending transfer.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Purchase WHERE P_Id=@PurchaseId AND Status='Completed') THROW 51413,'The source purchase must remain completed while preparing a transfer.',1;
  SELECT TOP(1) @UnitCost=Cost_Price FROM dbo.Purchase_Details WHERE Purchase_P_Id=@PurchaseId AND Product_P_Id=@ProductId ORDER BY PD_Id;
  IF @UnitCost IS NULL THROW 51414,'Product is not included in the source purchase.',1;
  SELECT @Available=Quantity FROM dbo.Inventory WITH(UPDLOCK,HOLDLOCK) WHERE B_Id=@SourceBranchId AND P_Id=@ProductId;
  SELECT @Already=COALESCE(SUM(Quantity),0) FROM dbo.Trans_Detail WHERE Trans_Id=@TransferId AND P_Id=@ProductId;
  IF @Available IS NULL OR @Available<@Already+@Quantity THROW 51415,'Insufficient source-branch stock for this product.',1;
  INSERT dbo.Trans_Detail(Quantity,Unit_Cost,Trans_Id,P_Id) VALUES(@Quantity,@UnitCost,@TransferId,@ProductId);
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_StockTransfer_Cancel @TransferId INT
AS BEGIN SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Stock_Trans WHERE Trans_Id=@TransferId AND Status='Pending') THROW 51420,'Only a pending stock transfer can be cancelled.',1;
 UPDATE dbo.Stock_Trans SET Status='Cancelled' WHERE Trans_Id=@TransferId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_StockTransfer_Approve @TransferId INT
AS
BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @PurchaseId INT,@SourceBranchId INT,@DestinationBranchId INT,@Status VARCHAR(50),@ManagerId INT;
  SELECT @PurchaseId=t.From_B_Id,@DestinationBranchId=t.To_B_Id,@Status=t.Status,@SourceBranchId=p.B_Id
  FROM dbo.Stock_Trans t WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Purchase p ON p.P_Id=t.From_B_Id WHERE t.Trans_Id=@TransferId;
  IF @PurchaseId IS NULL THROW 51430,'Stock transfer not found.',1;
  IF @Status<>'Pending' THROW 51431,'Only a pending stock transfer can be approved.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Purchase WHERE P_Id=@PurchaseId AND Status='Completed') THROW 51432,'The source purchase is no longer completed.',1;
  IF @SourceBranchId IS NULL THROW 51433,'Source purchase has no branch assigned.',1;
  IF @SourceBranchId=@DestinationBranchId THROW 51434,'Source and destination branches must be different.',1;
  SELECT @ManagerId=Manager_Id FROM dbo.Branches WHERE B_Id=@SourceBranchId;
  IF @ManagerId IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@DestinationBranchId) THROW 51435,'Source or destination branch not found.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Trans_Detail WHERE Trans_Id=@TransferId) THROW 51436,'A stock transfer must contain at least one item.',1;
  DECLARE @Items TABLE(ProductId INT PRIMARY KEY,Qty DECIMAL(18,3));
  INSERT @Items SELECT P_Id,SUM(Quantity) FROM dbo.Trans_Detail WHERE Trans_Id=@TransferId GROUP BY P_Id;
  IF EXISTS(SELECT 1 FROM @Items i LEFT JOIN dbo.Inventory inv WITH(UPDLOCK,HOLDLOCK) ON inv.B_Id=@SourceBranchId AND inv.P_Id=i.ProductId WHERE inv.Inv_Id IS NULL OR inv.Quantity<i.Qty)
   THROW 51437,'Insufficient source-branch stock for one or more products.',1;
  DECLARE @Today INT=CONVERT(INT,CONVERT(CHAR(8),GETDATE(),112)),@Now VARCHAR(50)=CONVERT(VARCHAR(50),SYSDATETIMEOFFSET(),127);
  UPDATE src SET Quantity=src.Quantity-i.Qty,Last_Update=@Today
  FROM dbo.Inventory src JOIN @Items i ON i.ProductId=src.P_Id WHERE src.B_Id=@SourceBranchId;
  MERGE dbo.Inventory WITH (HOLDLOCK) AS target
  USING @Items AS source ON target.B_Id=@DestinationBranchId AND target.P_Id=source.ProductId
  WHEN MATCHED THEN UPDATE SET Quantity=target.Quantity+source.Qty,Last_Update=@Today
  WHEN NOT MATCHED THEN INSERT(Quantity,Last_Update,B_Id,P_Id) VALUES(source.Qty,@Today,@DestinationBranchId,source.ProductId);
  INSERT dbo.Inv_Trans(Trans_Type,Quantity,Current_Balance,Reference_Id,Created_At,B_Id,P_Id,User_Id)
  SELECT 'TransferOut',i.Qty,src.Quantity,@TransferId,@Now,@SourceBranchId,i.ProductId,@ManagerId
  FROM @Items i JOIN dbo.Inventory src ON src.B_Id=@SourceBranchId AND src.P_Id=i.ProductId;
  INSERT dbo.Inv_Trans(Trans_Type,Quantity,Current_Balance,Reference_Id,Created_At,B_Id,P_Id,User_Id)
  SELECT 'TransferIn',i.Qty,dst.Quantity,@TransferId,@Now,@DestinationBranchId,i.ProductId,@ManagerId
  FROM @Items i JOIN dbo.Inventory dst ON dst.B_Id=@DestinationBranchId AND dst.P_Id=i.ProductId;
  UPDATE dbo.Stock_Trans SET Status='Approved' WHERE Trans_Id=@TransferId;
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_StockTransfer_Get
 @Id INT=NULL,@SourcePurchaseId INT=NULL,@SourceBranchId INT=NULL,@DestinationBranchId INT=NULL
AS BEGIN SET NOCOUNT ON;
 SELECT t.* FROM dbo.Stock_Trans t
 LEFT JOIN dbo.Purchase p ON p.P_Id=t.From_B_Id
 WHERE (@Id IS NULL OR t.Trans_Id=@Id)
 AND (@SourcePurchaseId IS NULL OR t.From_B_Id=@SourcePurchaseId)
 AND (@SourceBranchId IS NULL OR p.B_Id=@SourceBranchId)
 AND (@DestinationBranchId IS NULL OR t.To_B_Id=@DestinationBranchId)
 ORDER BY t.Trans_Date DESC;
END;
GO
