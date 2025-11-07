USE CarStoreDb;
GO

-- Stored Procedure: Get Cars by Price Range
CREATE OR ALTER PROCEDURE sp_GetCarsByPriceRange
    @MinPrice DECIMAL(18,2) = 0,
    @MaxPrice DECIMAL(18,2) = 999999
AS
BEGIN
    SELECT 
        c.Id,
        c.Make,
        c.Model,
        c.Year,
        c.VIN,
        c.Color,
        c.Mileage,
        c.Price,
        c.Quantity,
        c.Description,
        c.ImageUrl,
        b.Name AS BrandName,
        bt.Name AS BodyTypeName,
        cond.Name AS ConditionName,
        ft.Name AS FuelTypeName
    FROM Cars c
    INNER JOIN ReferenceData b ON c.BrandId = b.Id
    INNER JOIN ReferenceData bt ON c.BodyTypeId = bt.Id
    INNER JOIN ReferenceData cond ON c.ConditionId = cond.Id
    INNER JOIN ReferenceData ft ON c.FuelTypeId = ft.Id
    WHERE c.Price BETWEEN @MinPrice AND @MaxPrice
    ORDER BY c.Price;
END
GO

-- Stored Procedure: Get Low Stock Cars
CREATE OR ALTER PROCEDURE sp_GetLowStockCars
AS
BEGIN
    SELECT 
        c.Id,
        c.Make,
        c.Model,
        c.Year,
        c.Quantity,
        c.Price,
        b.Name AS BrandName
    FROM Cars c
    INNER JOIN ReferenceData b ON c.BrandId = b.Id
    WHERE c.Quantity <= 3
    ORDER BY c.Quantity, c.Make, c.Model;
END
GO

-- Stored Procedure: Update Car Stock
CREATE OR ALTER PROCEDURE sp_UpdateCarStock
    @CarId INT,
    @QuantityChange INT
AS
BEGIN
    UPDATE Cars 
    SET Quantity = CASE 
        WHEN (Quantity + @QuantityChange) < 0 THEN 0 
        ELSE (Quantity + @QuantityChange) 
    END,
    ModifiedDate = GETUTCDATE()
    WHERE Id = @CarId;
    
    SELECT Quantity FROM Cars WHERE Id = @CarId;
END
GO

-- Stored Procedure: Get Cars by Brand
CREATE OR ALTER PROCEDURE sp_GetCarsByBrand
    @BrandId INT
AS
BEGIN
    SELECT 
        c.Id,
        c.Make,
        c.Model,
        c.Year,
        c.VIN,
        c.Color,
        c.Mileage,
        c.Price,
        c.Quantity,
        c.Description,
        c.ImageUrl,
        b.Name AS BrandName,
        bt.Name AS BodyTypeName,
        cond.Name AS ConditionName,
        ft.Name AS FuelTypeName
    FROM Cars c
    INNER JOIN ReferenceData b ON c.BrandId = b.Id
    INNER JOIN ReferenceData bt ON c.BodyTypeId = bt.Id
    INNER JOIN ReferenceData cond ON c.ConditionId = cond.Id
    INNER JOIN ReferenceData ft ON c.FuelTypeId = ft.Id
    WHERE c.BrandId = @BrandId
    ORDER BY c.Year DESC, c.Model;
END
GO
