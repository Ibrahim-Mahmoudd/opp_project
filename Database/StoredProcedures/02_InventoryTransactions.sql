/*
    Inventory transaction procedures
    Stock balance and movement log are changed atomically.
*/
CREATE OR ALTER PROCEDURE dbo.usp_InventoryTransaction_Create
    @Trans_Type  VARCHAR(20),
    @Quantity    DECIMAL(18,3),
    @Reference_Id INT,
    @Created_At  VARCHAR(50),
    @B_Id        INT,
    @P_Id        INT,
    @User_Id     INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @PreviousBalance DECIMAL(18,3) = 0;
    DECLARE @NewBalance DECIMAL(18,3);
    DECLARE @MovementQuantity DECIMAL(18,3) = @Quantity;
    DECLARE @MovementType VARCHAR(50) = @Trans_Type;
    DECLARE @InventoryId INT;
    DECLARE @Today INT = CONVERT(INT, CONVERT(CHAR(8), GETDATE(), 112));

    IF @Trans_Type NOT IN ('In', 'Out', 'Adjustment')
        THROW 51001, 'Choose In, Out, or Adjustment.', 1;

    IF @Quantity < 0 OR @Quantity > 999999999999999.999
        THROW 51002, 'Quantity is outside the supported range.', 1;

    IF NULLIF(LTRIM(RTRIM(@Created_At)), '') IS NULL
       OR TRY_CONVERT(DATETIME2(7), @Created_At, 126) IS NULL
        THROW 51003, 'Enter a valid transaction date and time.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE B_Id = @B_Id)
           OR NOT EXISTS (SELECT 1 FROM dbo.Product WHERE P_Id = @P_Id)
           OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE User_Id = @User_Id)
            THROW 51004, 'Select an existing branch, product, and user.', 1;

        SELECT
            @InventoryId = Inv_Id,
            @PreviousBalance = Quantity
        FROM dbo.Inventory WITH (UPDLOCK, HOLDLOCK)
        WHERE B_Id = @B_Id AND P_Id = @P_Id;

        IF @Trans_Type = 'In'
        BEGIN
            IF @Quantity <= 0
                THROW 51005, 'Stock-in quantity must be greater than zero.', 1;
            SET @NewBalance = @PreviousBalance + @Quantity;
        END
        ELSE IF @Trans_Type = 'Out'
        BEGIN
            IF @Quantity <= 0
                THROW 51006, 'Stock-out quantity must be greater than zero.', 1;
            IF @InventoryId IS NULL OR @PreviousBalance < @Quantity
                THROW 51007, 'Insufficient stock at the selected branch.', 1;
            SET @NewBalance = @PreviousBalance - @Quantity;
        END
        ELSE
        BEGIN
            -- For Adjustment, @Quantity is the newly counted physical stock.
            SET @NewBalance = @Quantity;
            IF @NewBalance = @PreviousBalance
                THROW 51008, 'The counted stock matches the current balance; no adjustment is needed.', 1;

            SET @MovementQuantity = ABS(@NewBalance - @PreviousBalance);
            SET @MovementType = CASE
                WHEN @NewBalance > @PreviousBalance THEN 'AdjustmentIn'
                ELSE 'AdjustmentOut'
            END;
        END;

        IF @NewBalance < 0 OR @NewBalance > 999999999999999.999
            THROW 51009, 'The resulting stock is outside the supported range.', 1;

        IF @InventoryId IS NULL
        BEGIN
            INSERT INTO dbo.Inventory (Quantity, Last_Update, B_Id, P_Id)
            VALUES (@NewBalance, @Today, @B_Id, @P_Id);
        END
        ELSE
        BEGIN
            UPDATE dbo.Inventory
            SET Quantity = @NewBalance,
                Last_Update = @Today
            WHERE Inv_Id = @InventoryId;
        END;

        INSERT INTO dbo.Inv_Trans
            (Trans_Type, Quantity, Current_Balance, Reference_Id, Created_At, B_Id, P_Id, User_Id)
        VALUES
            (@MovementType, @MovementQuantity, @NewBalance, @Reference_Id,
             @Created_At, @B_Id, @P_Id, @User_Id);

        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Succeeded, @NewBalance AS Current_Balance;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_InventoryTransaction_GetAll
    @ProductId INT = NULL,
    @BranchId  INT = NULL,
    @UserId    INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT T_Id, Trans_Type, Quantity, Current_Balance, Reference_Id,
           Created_At, B_Id, P_Id, User_Id
    FROM dbo.Inv_Trans
    WHERE (@ProductId IS NULL OR P_Id = @ProductId)
      AND (@BranchId IS NULL OR B_Id = @BranchId)
      AND (@UserId IS NULL OR User_Id = @UserId)
    ORDER BY T_Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_InventoryTransaction_GetById
    @TransactionId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT T_Id, Trans_Type, Quantity, Current_Balance, Reference_Id,
           Created_At, B_Id, P_Id, User_Id
    FROM dbo.Inv_Trans
    WHERE T_Id = @TransactionId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_InventoryTransaction_GetByProduct
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT T_Id, Trans_Type, Quantity, Current_Balance, Reference_Id,
           Created_At, B_Id, P_Id, User_Id
    FROM dbo.Inv_Trans
    WHERE P_Id = @ProductId
    ORDER BY T_Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_InventoryTransaction_GetByBranch
    @BranchId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT T_Id, Trans_Type, Quantity, Current_Balance, Reference_Id,
           Created_At, B_Id, P_Id, User_Id
    FROM dbo.Inv_Trans
    WHERE B_Id = @BranchId
    ORDER BY T_Id DESC;
END;
GO
