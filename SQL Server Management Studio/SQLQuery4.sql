CREATE TABLE PoultryIncome (
    IncId INT PRIMARY KEY IDENTITY(1,1),
    FlockId INT, 
    SaleType NVARCHAR(50), 
    Quantity DECIMAL(18, 2),
    Rate DECIMAL(18, 2), 
    TotalAmount AS (Quantity * Rate),
    SaleDate DATE,
    User_ID INT,
    FOREIGN KEY (FlockId) REFERENCES PoultryFlocks(Id)
);