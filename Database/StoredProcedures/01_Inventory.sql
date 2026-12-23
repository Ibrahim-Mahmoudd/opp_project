/*
    Inventory read procedures
    Source schema: PosDbContext / Inventory
    These procedures are read-only.
*/
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetAll
    @ProductId INT = NULL,
    @BranchId  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Inv_Id, Quantity, Last_Update, B_Id, P_Id
    FROM dbo.Inventory
    WHERE (@ProductId IS NULL OR P_Id = @ProductId)
      AND (@BranchId IS NULL OR B_Id = @BranchId)
    ORDER BY Inv_Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetByBranch
    @BranchId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Inv_Id, Quantity, Last_Update, B_Id, P_Id
    FROM dbo.Inventory
    WHERE B_Id = @BranchId
    ORDER BY Inv_Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetByProduct
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Inv_Id, Quantity, Last_Update, B_Id, P_Id
    FROM dbo.Inventory
    WHERE P_Id = @ProductId
    ORDER BY Inv_Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetLowStock
    @Threshold DECIMAL(18,3) = 10.000
AS
BEGIN
    SET NOCOUNT ON;

    IF @Threshold < 0
        THROW 51000, 'Threshold cannot be negative.', 1;

    SELECT Inv_Id, Quantity, Last_Update, B_Id, P_Id
    FROM dbo.Inventory
    WHERE Quantity < @Threshold
    ORDER BY Quantity, B_Id, P_Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Inventory_CheckAvailability
    @ProductId INT,
    @BranchId  INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Inv_Id, Quantity, Last_Update, B_Id, P_Id
    FROM dbo.Inventory
    WHERE P_Id = @ProductId
      AND B_Id = @BranchId;
END;
GO
