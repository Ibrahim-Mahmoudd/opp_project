/*
 Payment operations currently exposed directly by PaymentServiceController.
 Existing business rule is preserved: amount must be at least the selected sale total.
*/
CREATE OR ALTER PROCEDURE dbo.usp_Payment_Get @PaymentId INT=NULL
AS
BEGIN SET NOCOUNT ON;
 SELECT * FROM dbo.Payment WHERE @PaymentId IS NULL OR Pay_Id=@PaymentId ORDER BY Pay_Date DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Payment_GetSales
AS
BEGIN SET NOCOUNT ON;
 SELECT * FROM dbo.Sales ORDER BY Sale_Date DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Payment_Create
 @PaymentDate DATE,@Amount INT,@PaymentMethod INT,@ReferenceNo INT,@Notes VARCHAR(50),@SaleId INT
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF @PaymentDate IS NULL THROW 51500,'A valid payment date is required.',1;
 IF @Amount<0 THROW 51501,'Payment amount cannot be negative.',1;
 IF @PaymentMethod NOT BETWEEN 1 AND 4 THROW 51502,'Select a valid payment method.',1;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @SaleTotal INT;
  SELECT @SaleTotal=Grand_Total FROM dbo.Sales WITH(UPDLOCK,HOLDLOCK) WHERE S_Id=@SaleId;
  IF @SaleTotal IS NULL THROW 51503,'The selected sale was not found.',1;
  IF @Amount<@SaleTotal THROW 51504,'Payment cannot be less than the sale total.',1;
  INSERT dbo.Payment(Pay_Date,Amount,Payment_Method,Reference_No,Notes,S_Id)
  VALUES(@PaymentDate,@Amount,@PaymentMethod,@ReferenceNo,@Notes,@SaleId);
  COMMIT;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Payment_Delete @PaymentId INT
AS
BEGIN SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Payment WHERE Pay_Id=@PaymentId) THROW 51510,'Payment was not found.',1;
 DELETE dbo.Payment WHERE Pay_Id=@PaymentId;
END;
GO
