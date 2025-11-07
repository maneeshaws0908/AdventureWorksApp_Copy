# CarStore - Car Dealership Management System

A modern car dealership management system built with ASP.NET Core, Entity Framework, and SQL Server. Browse different car brands, view detailed specifications, and manage inventory with advanced search capabilities.

## 🚗 Overview

CarStore is a comprehensive web application that demonstrates:
- **Clean Architecture** with Domain, Data, and Web layers
- **Entity Framework Core** with Code First migrations
- **Advanced Search & Filtering** capabilities
- **Responsive Bootstrap UI** with car images
- **Contact Management** and test drive scheduling
- **Inventory Management** with stock tracking

## 📊 Database Schema

### Tables (5 Core Tables)
| Table | Description | Records |
|-------|-------------|---------|
| `Cars` | Main inventory with vehicle details | 5 sample cars |
| `Customers` | Customer information and profiles | Extensible |
| `Orders` | Purchase orders and transactions | Extensible |
| `OrderItems` | Order line items and details | Extensible |
| `ReferenceData` | Lookup tables (brands, types, conditions) | 20 reference items |

### Views (4 Database Views)
| View | Description |
|------|-------------|
| `vw_CarInventorySummary` | Complete car inventory with status |
| `vw_BrandStatistics` | Statistics by brand |
| `vw_RecentCarAdditions` | Recently added vehicles |
| `vw_PriceRangeAnalysis` | Price distribution analysis |

### Stored Procedures (4 Procedures)
| Procedure | Description | Parameters |
|-----------|-------------|------------|
| `sp_GetCarsByPriceRange` | Filter cars by price range | @MinPrice, @MaxPrice |
| `sp_GetLowStockCars` | Find cars with low inventory | None |
| `sp_UpdateCarStock` | Update inventory levels | @CarId, @QuantityChange |
| `sp_GetCarsByBrand` | Get all cars for specific brand | @BrandId |

## 🛠 Technology Stack

- **Language**: C# (.NET 8.0)
- **Framework**: ASP.NET Core MVC
- **Data Access**: Entity Framework Core 8.0
- **Database**: SQL Server / SQLite (cross-platform)
- **Frontend**: Bootstrap 5, Razor Views, HTML5
- **Architecture**: Clean Architecture (Domain-Data-Web)

## 🏗 Project Structure

```
CarStore/
├── app/
│   ├── CarStore.Domain/          # 🎯 Domain models and business logic
│   │   ├── Cars/                 # Car entities, services, repositories
│   │   ├── Customers/            # Customer management
│   │   ├── Orders/               # Order processing
│   │   └── ReferenceData/        # Lookup tables (brands, types)
│   ├── CarStore.Data/            # 💾 Data access layer
│   │   ├── Repositories/         # Repository implementations
│   │   ├── Migrations/           # EF Core migrations
│   │   └── ApplicationDbContext.cs
│   ├── CarStore.Web/             # 🌐 Web application (MVC)
│   │   ├── Controllers/          # MVC Controllers
│   │   ├── Views/                # Razor Views
│   │   └── Models/               # View Models
│   └── CarStore.Domain.Tests/    # 🧪 Unit tests
├── sql/                          # 📄 Database scripts
│   ├── 01_CreateDatabase.sql     # Database creation
│   ├── 02_StoredProcedures.sql   # Stored procedures
│   └── 03_Views.sql              # Database views
└── CarStore.sln                  # 📦 Solution file
```

## 🚀 Features

### 🏠 Home Page
- Featured cars with high-quality images
- Price display and stock status
- Quick navigation to detailed views

### 🔍 Advanced Search & Filtering
- **Make & Model**: Text-based search
- **Year Range**: Min/Max year filtering
- **Price Range**: Budget-based filtering  
- **Specifications**: Body type, fuel type, condition
- **Inventory**: In-stock only option
- **Mileage**: Maximum mileage filtering

### 🚙 Car Details
- Complete vehicle specifications
- High-resolution car images (via Unsplash)
- VIN, mileage, condition, fuel type
- Real-time stock status with low stock alerts
- Contact dealer and test drive scheduling

### 🏢 Dealer Features
- **Contact Dealer**: Pre-filled contact forms with dealer info
- **Test Drive Scheduling**: Available time slots and requirements
- **Inventory Management**: Stock tracking and alerts

### 🎨 User Interface
- **Responsive Design**: Bootstrap 5 with mobile support
- **Visual Appeal**: Car images, badges, and modern styling
- **Navigation**: Brand-based filtering, breadcrumbs
- **Accessibility**: Semantic HTML and ARIA labels

## 📋 Sample Data

### Car Inventory (5 Vehicles)
| Make | Model | Year | Price | Type | Condition | Stock |
|------|-------|------|-------|------|-----------|-------|
| Toyota | Camry | 2023 | $28,500 | Sedan | New | 5 |
| Honda | Civic | 2022 | $24,000 | Sedan | Excellent | 3 |
| Ford | F-150 | 2023 | $35,000 | Truck | New | 2 |
| BMW | X5 | 2022 | $65,000 | SUV | Excellent | 1 |
| Mercedes-Benz | C-Class | 2021 | $45,000 | Sedan | Good | 2 |

### Reference Data (20 Items)
- **5 Brands**: Toyota, Honda, Ford, BMW, Mercedes-Benz
- **5 Body Types**: Sedan, SUV, Hatchback, Coupe, Truck  
- **5 Conditions**: New, Excellent, Good, Fair, Poor
- **5 Fuel Types**: Gasoline, Diesel, Hybrid, Electric, Plug-in Hybrid

## 🆚 Comparison with Bob's Bookstore

| Aspect | CarStore | Bob's Bookstore |
|--------|----------|-----------------|
| **Domain** | Automotive retail | Book retail |
| **Language** | C# (.NET 8.0) | C# (.NET 8.0) |
| **Framework** | ASP.NET Core MVC | ASP.NET Core MVC |
| **Data Access** | Entity Framework Core | Entity Framework Core |
| **Architecture** | Clean (Domain-Data-Web) | Clean (Domain-Data-Web) |
| **Database** | SQL Server/SQLite | SQL Server |
| **Tables** | 5 core tables | 8+ tables |
| **Views** | 4 database views | Multiple views |
| **Stored Procedures** | 4 procedures | Multiple procedures |
| **Search Features** | 8 filter criteria | Book-specific filters |
| **UI Framework** | Bootstrap 5 | Bootstrap 5 |
| **Images** | Car photos (Unsplash) | Book covers |
| **Business Logic** | Inventory, pricing, dealer contact | Orders, customers, offers |
| **Test Coverage** | Unit tests included | Comprehensive tests |

### Key Similarities
✅ **Same Architecture Pattern**: Domain-driven design with clean separation  
✅ **Same Technology Stack**: .NET 8, EF Core, ASP.NET MVC, Bootstrap  
✅ **Same Project Structure**: Multi-layer solution with proper dependencies  
✅ **Same Development Practices**: Migrations, repositories, services  

### Key Differences  
🔄 **Domain Focus**: Cars vs Books with different business rules  
🔄 **Search Complexity**: Automotive specs vs literary categories  
🔄 **Visual Elements**: Car photography vs book cover art  
🔄 **Business Processes**: Test drives & dealer contact vs book orders  

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- SQL Server (or SQLite for cross-platform)

### Windows Setup (Visual Studio)
1. **Clone Repository**:
   ```bash
   git clone https://github.com/maneeshaws0908/CarStore.git
   cd CarStore
   ```

2. **Open in Visual Studio**:
   - Open `CarStore.sln`
   - Set `CarStore.Web` as startup project

3. **Database Setup**:
   ```bash
   # Package Manager Console
   Update-Database
   ```

4. **Run Application**:
   - Press F5 or Ctrl+F5
   - Navigate to `https://localhost:5001`

### Cross-Platform Setup
1. **Build & Run**:
   ```bash
   cd app/CarStore.Web
   dotnet build
   dotnet run
   ```

2. **Database Migrations**:
   ```bash
   dotnet ef database update
   ```

## 🎯 Usage Examples

### Browse Cars
- Visit home page for featured vehicles
- Use "Browse Cars" for full inventory
- Apply filters for specific requirements

### Search & Filter
```
Price Range: $20,000 - $50,000
Year: 2020 - 2023
Body Type: SUV
Fuel Type: Hybrid
In Stock Only: ✓
```

### Contact & Test Drive
- Click "Contact Dealer" for immediate assistance
- Schedule test drives with available time slots
- View dealer information and location

## 🔧 Development

### Adding New Cars
```csharp
var newCar = new Car("Tesla", "Model 3", 2024, "VIN123", 
    brandId: 6, bodyTypeId: 6, conditionId: 11, 
    fuelTypeId: 19, price: 45000m, mileage: 0);
```

### Custom Stored Procedures
```sql
CREATE PROCEDURE sp_GetElectricCars
AS
SELECT * FROM Cars c
INNER JOIN ReferenceData r ON c.FuelTypeId = r.Id
WHERE r.Name = 'Electric'
```

## 📈 Future Enhancements

- **Authentication**: Customer login and profiles
- **Shopping Cart**: Multi-car selection and checkout
- **Financing**: Loan calculator and applications  
- **Reviews**: Customer ratings and testimonials
- **Admin Panel**: Inventory management interface
- **API Integration**: Third-party vehicle data sources

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📞 Support

For questions or issues:
- Open an issue in this repository
- Contact: [Your Contact Information]

---

**Built with ❤️ for automotive retail and .NET development learning**
