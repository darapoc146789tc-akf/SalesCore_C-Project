CREATE TABLE Sales (
    SaleID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT,
    SaleDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ProcessedByUserID INT NOT NULL,
    TotalAmount DECIMAL(10, 2) NOT NULL,
    TaxRate DECIMAL(5, 4) NOT NULL DEFAULT 0.0000,
    TaxAmount DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    PaymentMethod VARCHAR(20) NOT NULL DEFAULT 'Cash'
        CONSTRAINT CK_Sales_PaymentMethod CHECK (PaymentMethod IN ('Cash', 'Card', 'GCash', 'Bank Transfer')),
    PaymentAmount DECIMAL(10, 2) NOT NULL DEFAULT 0.00
        CONSTRAINT CK_Sales_PaymentAmount CHECK (PaymentAmount >= 0),
    ChangeDue DECIMAL(10, 2) NOT NULL DEFAULT 0.00
        CONSTRAINT CK_Sales_ChangeDue CHECK (ChangeDue >= 0),

    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (ProcessedByUserID) REFERENCES Users(UserID),
    CONSTRAINT CK_Sales_TaxRate CHECK (TaxRate >= 0 AND TaxRate <= 1),
    CONSTRAINT CK_Sales_TaxAmount CHECK (TaxAmount >= 0)
);
