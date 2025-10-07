-- Create stored procedure to insert person (Fixed version)
CREATE OR ALTER PROCEDURE [Person].[InsertPerson]
    @PersonType NCHAR(2),
    @Title NVARCHAR(8) = NULL,
    @FirstName NVARCHAR(50),
    @MiddleName NVARCHAR(50) = NULL,
    @LastName NVARCHAR(50),
    @NewPersonID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- First insert into Person.BusinessEntity to get a new BusinessEntityID
    INSERT INTO Person.BusinessEntity DEFAULT VALUES;
    SET @NewPersonID = SCOPE_IDENTITY();
    
    -- Then insert into Person.Person using the new BusinessEntityID
    INSERT INTO Person.Person (BusinessEntityID, PersonType, Title, FirstName, MiddleName, LastName, ModifiedDate)
    VALUES (@NewPersonID, @PersonType, @Title, @FirstName, @MiddleName, @LastName, GETDATE());
END
GO

-- Create stored procedure to get persons
CREATE OR ALTER PROCEDURE [Person].[GetPersons]
    @TopCount INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@TopCount) 
        BusinessEntityID,
        PersonType,
        Title,
        FirstName,
        MiddleName,
        LastName,
        ModifiedDate
    FROM Person.Person
    ORDER BY BusinessEntityID DESC;
END
GO

-- Create stored procedure to get person by ID
CREATE OR ALTER PROCEDURE [Person].[GetPersonById]
    @BusinessEntityID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        BusinessEntityID,
        PersonType,
        Title,
        FirstName,
        MiddleName,
        LastName,
        ModifiedDate
    FROM Person.Person
    WHERE BusinessEntityID = @BusinessEntityID;
END
GO
