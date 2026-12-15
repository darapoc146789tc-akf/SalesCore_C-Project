-- The filtered unique indexes on Customers (Phone/Email) require this when the
-- script is run standalone with sqlcmd, which defaults QUOTED_IDENTIFIER to OFF.
SET QUOTED_IDENTIFIER ON;

-- Demo users are seeded one by one: re-publishing fills in only the missing
-- accounts and never touches existing users or their passwords.
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (FirstName, LastName, Username, HashedPassword, Role)
    VALUES ('System', 'Administrator', 'admin', '$2a$12$Zek4ncWSnQ/KxhN2Twu1Q.iqR7OmtmSZwOPI93Os9Eb1L.8WD9MLK', 'Admin');
    PRINT 'Initial admin user inserted.';
END

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'dongie')
BEGIN
    INSERT INTO Users (FirstName, LastName, Username, HashedPassword, Role)
    VALUES ('Dongie', '', 'dongie', '$2a$12$dl2P0nmSyyKWIpohZw/sauz0vYUyweIqIcWzohV54BeC2N4iPUS3q', 'Cashier');
    PRINT 'Initial cashier user dongie inserted.';
END

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'rhenamae')
BEGIN
    INSERT INTO Users (FirstName, LastName, Username, HashedPassword, Role)
    VALUES ('Rhena', 'Mae', 'rhenamae', '$2a$12$s0By0ImwJJIkKgnENMYnH.lOCruPGTzHwoN0byN8Pnv8ZZYVKINR.', 'Cashier');
    PRINT 'Initial cashier user rhenamae inserted.';
END

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'manager')
    INSERT INTO Users (FirstName, LastName, Username, HashedPassword, Role)
    VALUES ('Store', 'Manager', 'manager', '$2a$12$teqaBcByac75s0IEmoU/3ud1zIVf.Z88zhXfYY.Dxc5rSUqCXUxTe', 'Manager');

-- Seed only the missing categories. Existing categories (and any products
-- pointing at them) are never deleted or renumbered on re-publish.
SET IDENTITY_INSERT Categories ON;

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryID = 1)
    INSERT INTO Categories (CategoryID, CategoryName, Description)
    VALUES (1, 'T-Shirts & Polos', 'Casual tops for everyday wear.');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryID = 2)
    INSERT INTO Categories (CategoryID, CategoryName, Description)
    VALUES (2, 'Denim & Jeans', 'All styles of essential denim wear.');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryID = 3)
    INSERT INTO Categories (CategoryID, CategoryName, Description)
    VALUES (3, 'Outerwear', 'Seasonal coats, jackets, and vests.');

SET IDENTITY_INSERT Categories OFF;
GO
GO

-- Seed only the missing suppliers; never delete existing ones on re-publish.
SET IDENTITY_INSERT Suppliers ON;

IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = 1)
    INSERT INTO Suppliers (SupplierID, SupplierName, ContactName, Address, Phone)
    VALUES (1, 'Prime Textile Co.', 'Alex Johnson', '405 West St, LA', '555-1001');

IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = 2)
    INSERT INTO Suppliers (SupplierID, SupplierName, ContactName, Address, Phone)
    VALUES (2, 'Global Apparel Corp', 'Brenda Lee', '19 Fashion Center, NY', '555-2002');

IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = 3)
    INSERT INTO Suppliers (SupplierID, SupplierName, ContactName, Address, Phone)
    VALUES (3, 'Urban Footwear Ltd', 'Carlos Vega', '789 Shoe Ln, Miami', '555-3003');

IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = 4)
    INSERT INTO Suppliers (SupplierID, SupplierName, ContactName, Address, Phone)
    VALUES (4, 'Accessory Hub', 'Diana King', '101 Bag Blvd, Chicago', '555-4004');

IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = 5)
    INSERT INTO Suppliers (SupplierID, SupplierName, ContactName, Address, Phone)
    VALUES (5, 'Quality Basics Inc', 'Ethan Harris', '222 Plain Rd, Dallas', '555-5005');

SET IDENTITY_INSERT Suppliers OFF;
GO

DECLARE @WalkInCustomerID INT;
IF NOT EXISTS (SELECT 1 FROM Customers WHERE FirstName = 'Walk-In' AND LastName = 'Customer')
BEGIN
    INSERT INTO Customers (FirstName, LastName, Phone, Email, LoyaltyPoints)
    VALUES ('Walk-In', 'Customer', NULL, NULL, 0);
    SET @WalkInCustomerID = SCOPE_IDENTITY();
    PRINT 'Dedicated "Walk-In Customer" record inserted. ID: ' + CAST(@WalkInCustomerID AS VARCHAR);
END
ELSE
BEGIN
    SELECT @WalkInCustomerID = CustomerID FROM Customers WHERE FirstName = 'Walk-In' AND LastName = 'Customer';
    PRINT 'Dedicated "Walk-In Customer" record already exists. ID: ' + CAST(@WalkInCustomerID AS VARCHAR);
END
GO

IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
DECLARE @WalkInCustomerID INT;
SELECT @WalkInCustomerID = CustomerID FROM Customers WHERE FirstName = 'Walk-In' AND LastName = 'Customer';

PRINT 'Seeding 100 Products, 500 Variants, and Initial Inventory...';

DECLARE @Counter INT = 1;
DECLARE @MaxRecords INT = 100;
DECLARE @MinCategoryID INT = 1;
DECLARE @MaxCategoryID INT = 3; 
DECLARE @MinSupplierID INT = 1;
DECLARE @MaxSupplierID INT = 5;
DECLARE @AdminUserID INT = 1;
DECLARE @VariantsPerProduct INT = 5;

DECLARE @Sizes TABLE (SizeName VARCHAR(20));
INSERT INTO @Sizes (SizeName) VALUES 
('XS'), ('S'), ('M'), ('L'), ('XL'), ('XXL');

DECLARE @Colors TABLE (ColorName VARCHAR(50));
INSERT INTO @Colors (ColorName) VALUES 
('Red'), ('Green'), ('Blue'), ('Purple'), ('Pink'), ('Yellow'), 
('White'), ('Black'), ('Orange');

DECLARE @ProductNames TABLE (CategoryID INT, NameTemplate VARCHAR(100));
INSERT INTO @ProductNames (CategoryID, NameTemplate) VALUES
(1, 'Classic Crewneck Tee'), (1, 'Performance Polo'), (1, 'Vintage Graphic Tee'), (1, 'Soft Cotton V-Neck'),
(2, 'Slim Fit Stretch Denim'), (2, 'Dark Wash Skinny Jean'), (2, 'High-Rise Bootcut'), (2, 'Distressed Trucker Jean'),
(3, 'Lightweight Bomber Jacket'), (3, 'All-Weather Parka'), (3, 'Wool Blend Trench Coat'), (3, 'Padded Gilet Vest');

WHILE @Counter <= @MaxRecords
BEGIN
    DECLARE @RandomCategory INT = (SELECT FLOOR(RAND() * (@MaxCategoryID - @MinCategoryID + 1)) + @MinCategoryID);
    DECLARE @RandomSupplier INT = (SELECT FLOOR(RAND() * (@MaxSupplierID - @MinSupplierID + 1)) + @MinSupplierID);
    
    DECLARE @BaseCost DECIMAL(12, 2) = ROUND(RAND() * 25.00 + 15.00, 2); 
    DECLARE @BaseSellingPrice DECIMAL(12, 2) = ROUND(@BaseCost * 1.65, 2); 
    
    DECLARE @NameTemplate VARCHAR(100);
    SELECT TOP 1 @NameTemplate = NameTemplate 
    FROM @ProductNames 
    WHERE CategoryID = @RandomCategory 
    ORDER BY NEWID();
    
    DECLARE @NewProductName VARCHAR(100) = @NameTemplate + ' - P' + CAST(@Counter AS VARCHAR(3));
    DECLARE @NewProductID INT;

    INSERT INTO Products (ProductName, CategoryID, SupplierID, Status)
    VALUES (@NewProductName, @RandomCategory, @RandomSupplier, 'Active');
    
    SET @NewProductID = SCOPE_IDENTITY();

    
    DECLARE @VariantCombinations TABLE (SizeName VARCHAR(20), ColorName VARCHAR(50), VariantIndex INT);

    INSERT INTO @VariantCombinations (SizeName, ColorName, VariantIndex)
    SELECT TOP (@VariantsPerProduct) 
        s.SizeName, 
        c.ColorName, 
        ROW_NUMBER() OVER (ORDER BY NEWID()) AS VariantIndex
    FROM @Sizes s
    CROSS JOIN @Colors c
    ORDER BY NEWID();

    
    DECLARE @CurrentSize VARCHAR(20);
    DECLARE @CurrentColor VARCHAR(50);
    DECLARE @CurrentVariantIndex INT;
    DECLARE @NewSKU VARCHAR(100);
    DECLARE @NewVariantID INT;

    DECLARE @VariantCost DECIMAL(12, 2);
    DECLARE @VariantSellingPrice DECIMAL(12, 2);

    DECLARE VariantCursor CURSOR FOR 
    SELECT SizeName, ColorName, VariantIndex FROM @VariantCombinations;
    
    OPEN VariantCursor;
    FETCH NEXT FROM VariantCursor INTO @CurrentSize, @CurrentColor, @CurrentVariantIndex;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @NewSKU = 'P' + CAST(@NewProductID AS VARCHAR) + '-' + CAST(@CurrentVariantIndex AS VARCHAR);

        SET @VariantCost = @BaseCost;
        SET @VariantSellingPrice = @BaseSellingPrice;

        IF @CurrentSize = 'XXL' OR @CurrentSize = 'XL'
        BEGIN
            SET @VariantCost = ROUND(@BaseCost * 1.10, 2);
            SET @VariantSellingPrice = ROUND(@BaseSellingPrice * 1.15, 2);
        END

        INSERT INTO ProductVariants (ProductID, SKU, Size, Color, CostPrice, SellingPrice, StockQuantity, ReorderLevel, Status)
        VALUES (@NewProductID, @NewSKU, @CurrentSize, @CurrentColor, @VariantCost, @VariantSellingPrice, 50, 5, 'Active');
        
        SET @NewVariantID = SCOPE_IDENTITY();
        
        INSERT INTO Inventory (VariantID, QuantityChange, Reason, ProcessedByUserID, Notes)
        VALUES (@NewVariantID, 50, 'Initial Receipt', @AdminUserID, 'Initial seed stock.');

        FETCH NEXT FROM VariantCursor INTO @CurrentSize, @CurrentColor, @CurrentVariantIndex;
    END

    CLOSE VariantCursor;
    DEALLOCATE VariantCursor;

    DELETE FROM @VariantCombinations;

    SET @Counter = @Counter + 1;
END

PRINT 'Successfully inserted ' + CAST(@MaxRecords AS VARCHAR) + ' products and ' + 
      CAST(@MaxRecords * @VariantsPerProduct AS VARCHAR) + ' associated variants/inventory records.';
END
ELSE
BEGIN
    PRINT 'Products already exist. Skipping product seed data.';
END
GO