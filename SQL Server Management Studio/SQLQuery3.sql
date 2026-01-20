CREATE TABLE PoultryExpenses (
ExpId INT PRIMARY KEY IDENTITY(1,1),
FlockId INT,  (Id column from PoultryFlocks)
ExpenseType NVARCHAR(100), -- Feed, Medicine, Vaccine, etc.
Amount DECIMAL(18, 2),
ExpenseDate DATE,
Note NVARCHAR(MAX),
User_ID INT,
FOREIGN KEY (FlockId) REFERENCES PoultryFlocks(Id)
);