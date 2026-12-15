CREATE TABLE SalesReturns (
    ReturnID INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT NOT NULL,
    ReturnDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ProcessedByUserID INT NOT NULL,
    RefundAmount DECIMAL(10, 2) NOT NULL
        CONSTRAINT CK_SalesReturns_RefundAmount CHECK (RefundAmount >= 0),
    RefundMethod VARCHAR(20) NOT NULL
        CONSTRAINT CK_SalesReturns_RefundMethod CHECK (RefundMethod IN ('Cash', 'Card', 'GCash', 'Bank Transfer')),
    Reason NVARCHAR(200) NOT NULL,
    Notes NVARCHAR(500) NULL,
    IsVoid BIT NOT NULL DEFAULT 0,

    FOREIGN KEY (SaleID) REFERENCES Sales(SaleID),
    FOREIGN KEY (ProcessedByUserID) REFERENCES Users(UserID)
);
