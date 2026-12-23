/*
  Master-data stored procedures.
  Existing EF entity/table names and columns are preserved.
  Delete operations rely on FK constraints to protect historical records.
*/
-- BRANCHES
CREATE OR ALTER PROCEDURE dbo.usp_Branch_Save
 @Id INT = NULL, @Name VARCHAR(10), @Phone VARCHAR(20), @Address VARCHAR(50), @Email VARCHAR(50), @ManagerId INT
AS
BEGIN
 SET NOCOUNT ON;
 IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE User_Id=@ManagerId) THROW 51100,'Manager not found.',1;
 IF @Id IS NULL
 BEGIN
  INSERT dbo.Branches(B_Name,Phone,Address,Email,Manager_Id) VALUES(@Name,@Phone,@Address,@Email,@ManagerId);
  RETURN;
 END
 ELSE
 BEGIN
  IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@Id) THROW 51101,'Branch not found.',1;
  UPDATE dbo.Branches SET B_Name=@Name,Phone=@Phone,Address=@Address,Email=@Email,Manager_Id=@ManagerId WHERE B_Id=@Id;
 END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Branch_Get @Id INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Branches WHERE @Id IS NULL OR B_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Branch_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@Id) THROW 51102,'Branch not found.',1; DELETE dbo.Branches WHERE B_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Branch_GetManager @BranchId INT
AS BEGIN SET NOCOUNT ON; SELECT u.* FROM dbo.Branches b JOIN dbo.Users u ON u.User_Id=b.Manager_Id WHERE b.B_Id=@BranchId; IF @@ROWCOUNT=0 THROW 51103,'Branch or manager not found.',1; END;
GO

-- CATEGORIES
CREATE OR ALTER PROCEDURE dbo.usp_Category_Save @Id INT=NULL,@Name VARCHAR(50),@Description VARCHAR(50)
AS BEGIN SET NOCOUNT ON;
 IF @Id IS NULL INSERT dbo.Categories(C_Name,Description) VALUES(@Name,@Description);
 ELSE BEGIN IF NOT EXISTS(SELECT 1 FROM dbo.Categories WHERE C_Id=@Id) THROW 51110,'Category not found.',1; UPDATE dbo.Categories SET C_Name=@Name,Description=@Description WHERE C_Id=@Id; END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Category_Get @Id INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Categories WHERE @Id IS NULL OR C_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Category_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Categories WHERE C_Id=@Id) THROW 51111,'Category not found.',1; DELETE dbo.Categories WHERE C_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Category_GetProducts @CategoryId INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Categories WHERE C_Id=@CategoryId) THROW 51112,'Category not found.',1; SELECT * FROM dbo.Product WHERE C_Id=@CategoryId; END;
GO

-- CUSTOMERS
CREATE OR ALTER PROCEDURE dbo.usp_Customer_Save @Id INT=NULL,@Name VARCHAR(50),@Address VARCHAR(50),@Phone VARCHAR(20),@BranchId INT=NULL
AS BEGIN SET NOCOUNT ON;
 IF @BranchId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId) THROW 51120,'Branch not found.',1;
 IF @Id IS NULL INSERT dbo.Customer(Name,Address,Phone,B_Id) VALUES(@Name,@Address,@Phone,@BranchId);
 ELSE BEGIN IF NOT EXISTS(SELECT 1 FROM dbo.Customer WHERE C_Id=@Id) THROW 51121,'Customer not found.',1; UPDATE dbo.Customer SET Name=@Name,Address=@Address,Phone=@Phone,B_Id=@BranchId WHERE C_Id=@Id; END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Customer_Get @Id INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Customer WHERE @Id IS NULL OR C_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Customer_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Customer WHERE C_Id=@Id) THROW 51122,'Customer not found.',1; DELETE dbo.Customer WHERE C_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Customer_GetSales @CustomerId INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Customer WHERE C_Id=@CustomerId) THROW 51123,'Customer not found.',1; SELECT * FROM dbo.Sales WHERE C_Id=@CustomerId; END;
GO

-- PRODUCTS
CREATE OR ALTER PROCEDURE dbo.usp_Product_Save @Id INT=NULL,@Name VARCHAR(50),@CostPrice INT,@SellingPrice INT,@TaxRate INT,@CategoryId INT
AS BEGIN SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Categories WHERE C_Id=@CategoryId) THROW 51130,'Category not found.',1;
 IF @CostPrice<0 OR @SellingPrice<0 OR @TaxRate<0 THROW 51131,'Price and tax values cannot be negative.',1;
 IF @Id IS NULL INSERT dbo.Product(P_Name,Cost_Price,Selling_Price,Tax_Rate,C_Id) VALUES(@Name,@CostPrice,@SellingPrice,@TaxRate,@CategoryId);
 ELSE BEGIN IF NOT EXISTS(SELECT 1 FROM dbo.Product WHERE P_Id=@Id) THROW 51132,'Product not found.',1; UPDATE dbo.Product SET P_Name=@Name,Cost_Price=@CostPrice,Selling_Price=@SellingPrice,Tax_Rate=@TaxRate,C_Id=@CategoryId WHERE P_Id=@Id; END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Product_Get @Id INT=NULL,@CategoryId INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Product WHERE (@Id IS NULL OR P_Id=@Id) AND (@CategoryId IS NULL OR C_Id=@CategoryId); END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Product_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Product WHERE P_Id=@Id) THROW 51133,'Product not found.',1; DELETE dbo.Product WHERE P_Id=@Id; END;
GO

-- SUPPLIERS
CREATE OR ALTER PROCEDURE dbo.usp_Supplier_Save @Id INT=NULL,@Name VARCHAR(50),@Phone VARCHAR(20),@Address VARCHAR(50),@Email VARCHAR(50),@TaxNo INT
AS BEGIN SET NOCOUNT ON;
 IF @Id IS NULL INSERT dbo.Suppliers(S_Name,Phone,Address,Email,Tax_No) VALUES(@Name,@Phone,@Address,@Email,@TaxNo);
 ELSE BEGIN IF NOT EXISTS(SELECT 1 FROM dbo.Suppliers WHERE S_Id=@Id) THROW 51140,'Supplier not found.',1; UPDATE dbo.Suppliers SET S_Name=@Name,Phone=@Phone,Address=@Address,Email=@Email,Tax_No=@TaxNo WHERE S_Id=@Id; END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Supplier_Get @Id INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Suppliers WHERE @Id IS NULL OR S_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Supplier_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Suppliers WHERE S_Id=@Id) THROW 51141,'Supplier not found.',1; DELETE dbo.Suppliers WHERE S_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Supplier_GetPurchases @SupplierId INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Suppliers WHERE S_Id=@SupplierId) THROW 51142,'Supplier not found.',1; SELECT * FROM dbo.Purchase WHERE S_Id=@SupplierId; END;
GO

-- ROLES
CREATE OR ALTER PROCEDURE dbo.usp_Role_Save @Id INT=NULL,@Name VARCHAR(50),@Description VARCHAR(50)
AS BEGIN SET NOCOUNT ON;
 IF @Id IS NULL INSERT dbo.Roles(R_Name,Description) VALUES(@Name,@Description);
 ELSE BEGIN IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE R_Id=@Id) THROW 51150,'Role not found.',1; UPDATE dbo.Roles SET R_Name=@Name,Description=@Description WHERE R_Id=@Id; END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Role_Get @Id INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Roles WHERE @Id IS NULL OR R_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Role_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE R_Id=@Id) THROW 51151,'Role not found.',1; DELETE dbo.Roles WHERE R_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Role_GetUsers @RoleId INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE R_Id=@RoleId) THROW 51152,'Role not found.',1; SELECT * FROM dbo.Users WHERE R_Id=@RoleId; END;
GO

-- USERS
CREATE OR ALTER PROCEDURE dbo.usp_User_Save @Id INT=NULL,@FirstName VARCHAR(50),@LastName VARCHAR(50),@Phone VARCHAR(20),@Email VARCHAR(50),@RoleId INT,@BranchId INT
AS BEGIN SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE R_Id=@RoleId) THROW 51160,'Role not found.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId) THROW 51161,'Branch not found.',1;
 IF @Id IS NULL INSERT dbo.Users(F_Name,L_Name,Phone,Email,R_Id,B_Id) VALUES(@FirstName,@LastName,@Phone,@Email,@RoleId,@BranchId);
 ELSE BEGIN IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE User_Id=@Id) THROW 51162,'User not found.',1; UPDATE dbo.Users SET F_Name=@FirstName,L_Name=@LastName,Phone=@Phone,Email=@Email,R_Id=@RoleId,B_Id=@BranchId WHERE User_Id=@Id; END
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_User_Get @Id INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.Users WHERE @Id IS NULL OR User_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_User_Delete @Id INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE User_Id=@Id) THROW 51163,'User not found.',1; DELETE dbo.Users WHERE User_Id=@Id; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_User_AssignRoleByName @UserId INT,@RoleName VARCHAR(50)
AS BEGIN SET NOCOUNT ON; DECLARE @RoleId INT=(SELECT TOP(1) R_Id FROM dbo.Roles WHERE R_Name=@RoleName ORDER BY R_Id); IF @RoleId IS NULL THROW 51164,'Role not found.',1; IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE User_Id=@UserId) THROW 51165,'User not found.',1; UPDATE dbo.Users SET R_Id=@RoleId WHERE User_Id=@UserId; END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_User_AssignBranch @UserId INT,@BranchId INT
AS BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId) THROW 51166,'Branch not found.',1; IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE User_Id=@UserId) THROW 51167,'User not found.',1; UPDATE dbo.Users SET B_Id=@BranchId WHERE User_Id=@UserId; END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Branch_AssignManager @BranchId INT, @ManagerId INT
AS
BEGIN
 SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE User_Id=@ManagerId) THROW 51104,'Manager not found.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Branches WHERE B_Id=@BranchId) THROW 51105,'Branch not found.',1;
 UPDATE dbo.Branches SET Manager_Id=@ManagerId WHERE B_Id=@BranchId;
END;
GO
