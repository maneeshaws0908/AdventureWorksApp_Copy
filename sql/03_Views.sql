USE CarStoreDb;
GO

-- View: Car Inventory Summary
CREATE OR ALTER VIEW vw_CarInventorySummary
AS
SELECT 
    c.Id,
    c.Make + ' ' + c.Model + ' (' + CAST(c.Year AS VARCHAR(4)) + ')' AS DisplayName,
    c.Make,
    c.Model,
    c.Year,
    c.Price,
    c.Mileage,
    c.Quantity,
    c.Color,
    b.Name AS Brand,
    bt.Name AS BodyType,
    cond.Name AS Condition,
    ft.Name AS FuelType,
    CASE 
        WHEN c.Quantity > 3 THEN 'In Stock'
        WHEN c.Quantity > 0 THEN 'Low Stock'
        ELSE 'Out of Stock'
    END AS StockStatus,
    c.CreatedDate,
    c.ModifiedDate
FROM Cars c
INNER JOIN ReferenceData b ON c.BrandId = b.Id AND b.Type = 'Brand'
INNER JOIN ReferenceData bt ON c.BodyTypeId = bt.Id AND bt.Type = 'BodyType'
INNER JOIN ReferenceData cond ON c.ConditionId = cond.Id AND cond.Type = 'Condition'
INNER JOIN ReferenceData ft ON c.FuelTypeId = ft.Id AND ft.Type = 'FuelType';
GO

-- View: Brand Statistics
CREATE OR ALTER VIEW vw_BrandStatistics
AS
SELECT 
    b.Id AS BrandId,
    b.Name AS BrandName,
    COUNT(c.Id) AS TotalCars,
    SUM(c.Quantity) AS TotalInventory,
    AVG(c.Price) AS AveragePrice,
    MIN(c.Price) AS MinPrice,
    MAX(c.Price) AS MaxPrice,
    COUNT(CASE WHEN c.Quantity > 0 THEN 1 END) AS CarsInStock,
    COUNT(CASE WHEN c.Quantity <= 3 AND c.Quantity > 0 THEN 1 END) AS LowStockCars
FROM ReferenceData b
LEFT JOIN Cars c ON b.Id = c.BrandId
WHERE b.Type = 'Brand'
GROUP BY b.Id, b.Name;
GO

-- View: Recent Car Additions
CREATE OR ALTER VIEW vw_RecentCarAdditions
AS
SELECT TOP 10
    c.Id,
    c.Make + ' ' + c.Model + ' (' + CAST(c.Year AS VARCHAR(4)) + ')' AS DisplayName,
    c.Price,
    c.Mileage,
    c.Quantity,
    b.Name AS Brand,
    cond.Name AS Condition,
    c.CreatedDate
FROM Cars c
INNER JOIN ReferenceData b ON c.BrandId = b.Id
INNER JOIN ReferenceData cond ON c.ConditionId = cond.Id
ORDER BY c.CreatedDate DESC;
GO

-- View: Price Range Analysis
CREATE OR ALTER VIEW vw_PriceRangeAnalysis
AS
SELECT 
    CASE 
        WHEN Price < 20000 THEN 'Under $20K'
        WHEN Price < 35000 THEN '$20K - $35K'
        WHEN Price < 50000 THEN '$35K - $50K'
        WHEN Price < 75000 THEN '$50K - $75K'
        ELSE 'Over $75K'
    END AS PriceRange,
    COUNT(*) AS CarCount,
    AVG(Price) AS AveragePrice,
    SUM(Quantity) AS TotalInventory
FROM Cars
GROUP BY 
    CASE 
        WHEN Price < 20000 THEN 'Under $20K'
        WHEN Price < 35000 THEN '$20K - $35K'
        WHEN Price < 50000 THEN '$35K - $50K'
        WHEN Price < 75000 THEN '$50K - $75K'
        ELSE 'Over $75K'
    END;
GO
