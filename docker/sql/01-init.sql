IF DB_ID('CrudTestDb') IS NULL
BEGIN
    CREATE DATABASE CrudTestDb;
END;
GO

USE CrudTestDb;
GO

IF OBJECT_ID('dbo.OrderItem', 'U') IS NOT NULL DROP TABLE dbo.OrderItem;
IF OBJECT_ID('dbo.[Order]', 'U') IS NOT NULL DROP TABLE dbo.[Order];
IF OBJECT_ID('dbo.Product', 'U') IS NOT NULL DROP TABLE dbo.Product;
IF OBJECT_ID('dbo.Customer', 'U') IS NOT NULL DROP TABLE dbo.Customer;
IF OBJECT_ID('lookup.OrderStatus', 'U') IS NOT NULL DROP TABLE lookup.OrderStatus;
IF OBJECT_ID('lookup.Category', 'U') IS NOT NULL DROP TABLE lookup.Category;
GO

IF SCHEMA_ID('lookup') IS NULL
    EXEC('CREATE SCHEMA lookup');
GO

CREATE TABLE lookup.Category
(
    CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Category PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.Product
(
    ProductId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Product PRIMARY KEY,
    CategoryId INT NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryId) REFERENCES lookup.Category(CategoryId)
);
GO

CREATE TABLE lookup.OrderStatus
(
    OrderStatusId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatus PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE dbo.Customer
(
    CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customer PRIMARY KEY,
    Email NVARCHAR(200) NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    CONSTRAINT UQ_Customer_Email UNIQUE (Email)
);
GO

CREATE TABLE dbo.[Order]
(
    OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Order PRIMARY KEY,
    CustomerId INT NOT NULL,
    OrderStatusId INT NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Order_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Order_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customer(CustomerId),
    CONSTRAINT FK_Order_OrderStatus FOREIGN KEY (OrderStatusId) REFERENCES lookup.OrderStatus(OrderStatusId)
);
GO

CREATE TABLE dbo.OrderItem
(
    OrderItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItem PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItem_Order FOREIGN KEY (OrderId) REFERENCES dbo.[Order](OrderId),
    CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product(ProductId)
);
GO

INSERT INTO lookup.Category (Name)
VALUES
    (N'Electronics'),
    (N'Books'),
    (N'Home');
GO

INSERT INTO lookup.OrderStatus (Name)
VALUES
    (N'Pending'),
    (N'Paid'),
    (N'Shipped'),
    (N'Cancelled');
GO

INSERT INTO dbo.Product (CategoryId, Name, Price)
VALUES
    (1, N'Noise Cancelling Headphones', 199.99),
    (1, N'Bluetooth Speaker', 89.00),
    (2, N'Clean Architecture', 39.90),
    (2, N'The Pragmatic Programmer', 42.50),
    (3, N'Office Desk Lamp', 29.99),
    (3, N'Ergonomic Chair Cushion', 34.99);
GO

INSERT INTO dbo.Customer (Email, FullName)
VALUES
    (N'alice@example.com', N'Alice Rossi'),
    (N'bob@example.com', N'Bob Bianchi');
GO

INSERT INTO dbo.[Order] (CustomerId, OrderStatusId)
VALUES
    (1, 2),
    (2, 1);
GO

INSERT INTO dbo.OrderItem (OrderId, ProductId, Quantity, UnitPrice)
VALUES
    (1, 1, 1, 199.99),
    (1, 3, 1, 39.90),
    (2, 2, 2, 89.00);
GO
