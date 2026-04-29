-- יצירת בסיס הנתונים
CREATE DATABASE SmartInventoryDB;
GO

USE SmartInventoryDB;
GO

-- 1. טבלת ספקים (Suppliers)
CREATE TABLE Suppliers (
    SupplierID INT PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100)
);

-- 2. טבלת מוצרים (Products)
CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    Barcode NVARCHAR(50) UNIQUE NOT NULL, 
    ProductName NVARCHAR(100) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    CurrentStock FLOAT DEFAULT 0,
    MinStockThreshold FLOAT DEFAULT 10, 
    SupplierID INT, 
    CONSTRAINT FK_Product_Supplier FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID)
);

