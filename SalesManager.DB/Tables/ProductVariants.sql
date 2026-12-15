CREATE TABLE ProductVariants (
    VariantID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT NOT NULL,
    SKU VARCHAR(100) UNIQUE NOT NULL,
    Size VARCHAR(20) NOT NULL,
    Color VARCHAR(50) NOT NULL,
    CostPrice DECIMAL(12, 2) NOT NULL,
    SellingPrice DECIMAL(12, 2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0 CONSTRAINT CK_ProductVariants_StockQuantity CHECK (StockQuantity >= 0),
    ReorderLevel INT NOT NULL DEFAULT 5,
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Active', 'Discontinued')) DEFAULT 'Active',
    UnitOfMeasure VARCHAR(10) NOT NULL DEFAULT 'Piece'
        CONSTRAINT CK_ProductVariants_Unit CHECK (UnitOfMeasure IN ('Piece', 'Pair', 'Set', 'Box', 'Pack')),
    ContentUnit VARCHAR(10) NULL,
    UnitsPerPackage INT NULL,
    -- Both NULL preserves legacy packages pending setup. Procedures require details on save.
    CONSTRAINT CK_ProductVariants_Contents CHECK (
        (ContentUnit IS NULL AND UnitsPerPackage IS NULL)
        OR (UnitOfMeasure IN ('Pack','Box') AND ContentUnit IS NOT NULL
            AND ContentUnit IN ('Piece','Pair','Set') AND UnitsPerPackage IS NOT NULL AND UnitsPerPackage > 0)),
    SellingUnit AS CASE
        WHEN UnitOfMeasure NOT IN ('Pack','Box') THEN UnitOfMeasure
        WHEN UnitsPerPackage IS NULL THEN UnitOfMeasure + ' - setup required'
        ELSE CONCAT(UnitOfMeasure, ' of ', UnitsPerPackage, ' ', LOWER(ContentUnit),
                    CASE WHEN UnitsPerPackage = 1 THEN '' ELSE 's' END) END,

    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
