CREATE TABLE PoultryIncome (
    IncId INT PRIMARY KEY IDENTITY(1,1),
    FlockId INT,
    IncomeType NVARCHAR(100),
    Amount DECIMAL(18, 2),
    IncomeDate DATE,
    User_ID INT,
    FOREIGN KEY (FlockId) REFERENCES PoultryFlocks(Id)
);