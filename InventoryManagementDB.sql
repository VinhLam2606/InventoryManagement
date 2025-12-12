CREATE DATABASE WarehouseDB;
GO

USE WarehouseDB;
GO

---------------------------------------------
-- 1. USERS: Đăng nhập
---------------------------------------------
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,   -- mật khẩu hash hoặc plain
    FullName NVARCHAR(100),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- Tạo user admin mặc định (mật khẩu chưa hash)
INSERT INTO Users (Username, PasswordHash, FullName)
VALUES ('admin', '123456', N'Quản trị');
GO


---------------------------------------------
-- 2. PRODUCTS: Sản phẩm trong kho
---------------------------------------------
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode NVARCHAR(50) NOT NULL UNIQUE,   
    ProductName NVARCHAR(100) NOT NULL,
    Unit NVARCHAR(20),           
    Quantity INT DEFAULT 0,      
    Price DECIMAL(18,2) DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO
