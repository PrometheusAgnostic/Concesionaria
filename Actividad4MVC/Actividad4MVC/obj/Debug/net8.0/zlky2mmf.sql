IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250901021437_agregarTabla'
)
BEGIN
    CREATE TABLE [ClientesRegionales] (
        [IdCliente] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ClientesRegionales] PRIMARY KEY ([IdCliente])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250901021437_agregarTabla'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250901021437_agregarTabla', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Alphabetical_list_of_products] (
        [ProductID] int NOT NULL,
        [ProductName] nvarchar(40) NOT NULL,
        [SupplierID] int NULL,
        [CategoryID] int NULL,
        [QuantityPerUnit] nvarchar(20) NULL,
        [UnitPrice] money NULL,
        [UnitsInStock] smallint NULL,
        [UnitsOnOrder] smallint NULL,
        [ReorderLevel] smallint NULL,
        [Discontinued] bit NOT NULL,
        [CategoryName] nvarchar(15) NOT NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryID] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(15) NOT NULL,
        [Description] ntext NULL,
        [Picture] image NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Category_Sales_for_1997s] (
        [CategoryName] nvarchar(15) NOT NULL,
        [CategorySales] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Current_Product_Lists] (
        [ProductID] int NOT NULL,
        [ProductName] nvarchar(40) NOT NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Customer_and_Suppliers_by_Cities] (
        [City] nvarchar(15) NULL,
        [CompanyName] nvarchar(40) NOT NULL,
        [ContactName] nvarchar(30) NULL,
        [Relationship] varchar(9) NOT NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [CustomerDemographics] (
        [CustomerTypeID] nvarchar(10) NOT NULL,
        [CustomerDesc] ntext NULL,
        CONSTRAINT [PK_CustomerDemographics] PRIMARY KEY ([CustomerTypeID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Customers] (
        [CustomerID] nvarchar(5) NOT NULL,
        [CompanyName] nvarchar(40) NOT NULL,
        [ContactName] nvarchar(30) NULL,
        [ContactTitle] nvarchar(30) NULL,
        [Address] nvarchar(60) NULL,
        [City] nvarchar(15) NULL,
        [Region] nvarchar(15) NULL,
        [PostalCode] nvarchar(10) NULL,
        [Country] nvarchar(15) NULL,
        [Phone] nvarchar(24) NULL,
        [Fax] nvarchar(24) NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Employees] (
        [EmployeeID] int NOT NULL IDENTITY,
        [LastName] nvarchar(20) NOT NULL,
        [FirstName] nvarchar(10) NOT NULL,
        [Title] nvarchar(30) NULL,
        [TitleOfCourtesy] nvarchar(25) NULL,
        [BirthDate] datetime NULL,
        [HireDate] datetime NULL,
        [Address] nvarchar(60) NULL,
        [City] nvarchar(15) NULL,
        [Region] nvarchar(15) NULL,
        [PostalCode] nvarchar(10) NULL,
        [Country] nvarchar(15) NULL,
        [HomePhone] nvarchar(24) NULL,
        [Extension] nvarchar(4) NULL,
        [Photo] image NULL,
        [Notes] ntext NULL,
        [ReportsTo] int NULL,
        [PhotoPath] nvarchar(255) NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([EmployeeID]),
        CONSTRAINT [FK_Employees_Employees_ReportsTo] FOREIGN KEY ([ReportsTo]) REFERENCES [Employees] ([EmployeeID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Invoices] (
        [ShipName] nvarchar(40) NULL,
        [ShipAddress] nvarchar(60) NULL,
        [ShipCity] nvarchar(15) NULL,
        [ShipRegion] nvarchar(15) NULL,
        [ShipPostalCode] nvarchar(10) NULL,
        [ShipCountry] nvarchar(15) NULL,
        [CustomerID] nvarchar(5) NULL,
        [CustomerName] nvarchar(40) NOT NULL,
        [Address] nvarchar(60) NULL,
        [City] nvarchar(15) NULL,
        [Region] nvarchar(15) NULL,
        [PostalCode] nvarchar(10) NULL,
        [Country] nvarchar(15) NULL,
        [Salesperson] nvarchar(31) NOT NULL,
        [OrderID] int NOT NULL,
        [OrderDate] datetime NULL,
        [RequiredDate] datetime NULL,
        [ShippedDate] datetime NULL,
        [ShipperName] nvarchar(40) NOT NULL,
        [ProductID] int NOT NULL,
        [ProductName] nvarchar(40) NOT NULL,
        [UnitPrice] money NOT NULL,
        [Quantity] smallint NOT NULL,
        [Discount] real NOT NULL,
        [ExtendedPrice] money NULL,
        [Freight] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Order_Details_Extendeds] (
        [OrderID] int NOT NULL,
        [ProductID] int NOT NULL,
        [ProductName] nvarchar(40) NOT NULL,
        [UnitPrice] money NOT NULL,
        [Quantity] smallint NOT NULL,
        [Discount] real NOT NULL,
        [ExtendedPrice] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Order_Subtotals] (
        [OrderID] int NOT NULL,
        [Subtotal] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Orders_Qries] (
        [OrderID] int NOT NULL,
        [CustomerID] nvarchar(5) NULL,
        [EmployeeID] int NULL,
        [OrderDate] datetime NULL,
        [RequiredDate] datetime NULL,
        [ShippedDate] datetime NULL,
        [ShipVia] int NULL,
        [Freight] money NULL,
        [ShipName] nvarchar(40) NULL,
        [ShipAddress] nvarchar(60) NULL,
        [ShipCity] nvarchar(15) NULL,
        [ShipRegion] nvarchar(15) NULL,
        [ShipPostalCode] nvarchar(10) NULL,
        [ShipCountry] nvarchar(15) NULL,
        [CompanyName] nvarchar(40) NOT NULL,
        [Address] nvarchar(60) NULL,
        [City] nvarchar(15) NULL,
        [Region] nvarchar(15) NULL,
        [PostalCode] nvarchar(10) NULL,
        [Country] nvarchar(15) NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Product_Sales_for_1997s] (
        [CategoryName] nvarchar(15) NOT NULL,
        [ProductName] nvarchar(40) NOT NULL,
        [ProductSales] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Products_Above_Average_Prices] (
        [ProductName] nvarchar(40) NOT NULL,
        [UnitPrice] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Products_by_Categories] (
        [CategoryName] nvarchar(15) NOT NULL,
        [ProductName] nvarchar(40) NOT NULL,
        [QuantityPerUnit] nvarchar(20) NULL,
        [UnitsInStock] smallint NULL,
        [Discontinued] bit NOT NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Quarterly_Orders] (
        [CustomerID] nvarchar(5) NULL,
        [CompanyName] nvarchar(40) NULL,
        [City] nvarchar(15) NULL,
        [Country] nvarchar(15) NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Region] (
        [RegionID] int NOT NULL IDENTITY,
        [RegionDescription] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Region] PRIMARY KEY ([RegionID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Sales_by_Categories] (
        [CategoryID] int NOT NULL,
        [CategoryName] nvarchar(15) NOT NULL,
        [ProductName] nvarchar(40) NOT NULL,
        [ProductSales] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Sales_Totals_by_Amounts] (
        [SaleAmount] money NULL,
        [OrderID] int NOT NULL,
        [CompanyName] nvarchar(40) NOT NULL,
        [ShippedDate] datetime NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Shippers] (
        [ShipperID] int NOT NULL IDENTITY,
        [CompanyName] nvarchar(40) NOT NULL,
        [Phone] nvarchar(24) NULL,
        CONSTRAINT [PK_Shippers] PRIMARY KEY ([ShipperID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Summary_of_Sales_by_Quarters] (
        [ShippedDate] datetime NULL,
        [OrderID] int NOT NULL,
        [Subtotal] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Summary_of_Sales_by_Years] (
        [ShippedDate] datetime NULL,
        [OrderID] int NOT NULL,
        [Subtotal] money NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Suppliers] (
        [SupplierID] int NOT NULL IDENTITY,
        [CompanyName] nvarchar(40) NOT NULL,
        [ContactName] nvarchar(30) NULL,
        [ContactTitle] nvarchar(30) NULL,
        [Address] nvarchar(60) NULL,
        [City] nvarchar(15) NULL,
        [Region] nvarchar(15) NULL,
        [PostalCode] nvarchar(10) NULL,
        [Country] nvarchar(15) NULL,
        [Phone] nvarchar(24) NULL,
        [Fax] nvarchar(24) NULL,
        [HomePage] ntext NULL,
        CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [CustomerCustomerDemographic] (
        [CustomerID] nvarchar(5) NOT NULL,
        [CustomerTypeID] nvarchar(10) NOT NULL,
        CONSTRAINT [PK_CustomerCustomerDemographic] PRIMARY KEY ([CustomerID], [CustomerTypeID]),
        CONSTRAINT [FK_CustomerCustomerDemographic_CustomerDemographics_CustomerTypeID] FOREIGN KEY ([CustomerTypeID]) REFERENCES [CustomerDemographics] ([CustomerTypeID]) ON DELETE CASCADE,
        CONSTRAINT [FK_CustomerCustomerDemographic_Customers_CustomerID] FOREIGN KEY ([CustomerID]) REFERENCES [Customers] ([CustomerID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Territories] (
        [TerritoryID] nvarchar(20) NOT NULL,
        [TerritoryDescription] nvarchar(50) NOT NULL,
        [RegionID] int NOT NULL,
        CONSTRAINT [PK_Territories] PRIMARY KEY ([TerritoryID]),
        CONSTRAINT [FK_Territories_Region_RegionID] FOREIGN KEY ([RegionID]) REFERENCES [Region] ([RegionID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Orders] (
        [OrderID] int NOT NULL IDENTITY,
        [CustomerID] nvarchar(5) NULL,
        [EmployeeID] int NULL,
        [OrderDate] datetime NULL,
        [RequiredDate] datetime NULL,
        [ShippedDate] datetime NULL,
        [ShipVia] int NULL,
        [Freight] money NULL,
        [ShipName] nvarchar(40) NULL,
        [ShipAddress] nvarchar(60) NULL,
        [ShipCity] nvarchar(15) NULL,
        [ShipRegion] nvarchar(15) NULL,
        [ShipPostalCode] nvarchar(10) NULL,
        [ShipCountry] nvarchar(15) NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderID]),
        CONSTRAINT [FK_Orders_Customers_CustomerID] FOREIGN KEY ([CustomerID]) REFERENCES [Customers] ([CustomerID]),
        CONSTRAINT [FK_Orders_Employees_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [Employees] ([EmployeeID]),
        CONSTRAINT [FK_Orders_Shippers_ShipVia] FOREIGN KEY ([ShipVia]) REFERENCES [Shippers] ([ShipperID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Products] (
        [ProductID] int NOT NULL IDENTITY,
        [ProductName] nvarchar(40) NOT NULL,
        [SupplierID] int NULL,
        [CategoryID] int NULL,
        [QuantityPerUnit] nvarchar(20) NULL,
        [UnitPrice] money NULL,
        [UnitsInStock] smallint NULL,
        [UnitsOnOrder] smallint NULL,
        [ReorderLevel] smallint NULL,
        [Discontinued] bit NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductID]),
        CONSTRAINT [FK_Products_Categories_CategoryID] FOREIGN KEY ([CategoryID]) REFERENCES [Categories] ([CategoryID]),
        CONSTRAINT [FK_Products_Suppliers_SupplierID] FOREIGN KEY ([SupplierID]) REFERENCES [Suppliers] ([SupplierID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [EmployeeTerritory] (
        [EmployeeID] int NOT NULL,
        [TerritoryID] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_EmployeeTerritory] PRIMARY KEY ([EmployeeID], [TerritoryID]),
        CONSTRAINT [FK_EmployeeTerritory_Employees_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [Employees] ([EmployeeID]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeTerritory_Territories_TerritoryID] FOREIGN KEY ([TerritoryID]) REFERENCES [Territories] ([TerritoryID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE TABLE [Order Details] (
        [OrderID] int NOT NULL,
        [ProductID] int NOT NULL,
        [UnitPrice] money NOT NULL,
        [Quantity] smallint NOT NULL,
        [Discount] real NOT NULL,
        CONSTRAINT [PK_Order Details] PRIMARY KEY ([OrderID], [ProductID]),
        CONSTRAINT [FK_Order Details_Orders_OrderID] FOREIGN KEY ([OrderID]) REFERENCES [Orders] ([OrderID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Order Details_Products_ProductID] FOREIGN KEY ([ProductID]) REFERENCES [Products] ([ProductID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CategoryName] ON [Categories] ([CategoryName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [IX_CustomerCustomerDemographic_CustomerTypeID] ON [CustomerCustomerDemographic] ([CustomerTypeID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [City] ON [Customers] ([City]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CompanyName] ON [Customers] ([CompanyName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [PostalCode] ON [Customers] ([PostalCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [Region] ON [Customers] ([Region]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [IX_Employees_ReportsTo] ON [Employees] ([ReportsTo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [LastName] ON [Employees] ([LastName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [PostalCode] ON [Employees] ([PostalCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [IX_EmployeeTerritory_TerritoryID] ON [EmployeeTerritory] ([TerritoryID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [OrderID] ON [Order Details] ([OrderID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [OrdersOrder_Details] ON [Order Details] ([OrderID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [ProductID] ON [Order Details] ([ProductID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [ProductsOrder_Details] ON [Order Details] ([ProductID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CustomerID] ON [Orders] ([CustomerID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CustomersOrders] ON [Orders] ([CustomerID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [EmployeeID] ON [Orders] ([EmployeeID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [EmployeesOrders] ON [Orders] ([EmployeeID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [OrderDate] ON [Orders] ([OrderDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [ShippedDate] ON [Orders] ([ShippedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [ShippersOrders] ON [Orders] ([ShipVia]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [ShipPostalCode] ON [Orders] ([ShipPostalCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CategoriesProducts] ON [Products] ([CategoryID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CategoryID] ON [Products] ([CategoryID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [ProductName] ON [Products] ([ProductName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [SupplierID] ON [Products] ([SupplierID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [SuppliersProducts] ON [Products] ([SupplierID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [CompanyName] ON [Suppliers] ([CompanyName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [PostalCode] ON [Suppliers] ([PostalCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    CREATE INDEX [IX_Territories_RegionID] ON [Territories] ([RegionID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250908013125_anadirTabla'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250908013125_anadirTabla', N'8.0.0');
END;
GO

COMMIT;
GO

