# AdventureWorks Entity Framework Sample

A sample .NET application demonstrating Entity Framework Core with SQL Server stored procedures using the AdventureWorks database.

## Overview

This project showcases how to:
- Connect to SQL Server using Entity Framework Core
- Implement stored procedures with Entity Framework
- Perform CRUD operations using stored procedures
- Handle database connections and error management

## Architecture

```
AdventureWorksApp/
├── Models/
│   └── Person.cs              # Entity model for Person table
├── Data/
│   └── AdventureWorksContext.cs   # DbContext with stored procedures
├── Program.cs                 # Main application entry point
├── StoredProcedures.sql      # SQL scripts for stored procedures
└── README.md                 # This file
```

## Prerequisites

- .NET 8.0 SDK
- SQL Server (on-premises or cloud)
- AdventureWorks 2019 database
- Visual Studio Code or Visual Studio

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/maneeshaws0908/AdventureWorksApp.git
cd AdventureWorksApp
```

### 2. Install Dependencies

```bash
dotnet restore
```

### 3. Configure Database Connection

Update the connection string in `Data/AdventureWorksContext.cs`:

```csharp
var connectionString = "Server=shmanee-sqlserver-db.c2bo0egmgcrj.us-east-1.rds.amazonaws.com;Database=AdventureWorks2019;User Id=admin;Password=<your-password>;TrustServerCertificate=true;";
```

### 4. Create Stored Procedures

Execute the SQL scripts in `StoredProcedures.sql` on your AdventureWorks database:

```sql
-- Run these stored procedures in your SQL Server
EXEC [Person].[InsertPerson] 'IN', 'Mr.', 'John', 'M', 'Doe', @NewPersonID OUTPUT
EXEC [Person].[GetPersons] 5
EXEC [Person].[GetPersonById] 1
```

### 5. Run the Application

```bash
dotnet build
dotnet run
```

## Features

### Stored Procedures Implemented

| Procedure | Description | Parameters |
|-----------|-------------|------------|
| `InsertPerson` | Adds new person to database | PersonType, Title, FirstName, MiddleName, LastName |
| `GetPersons` | Retrieves top N persons | TopCount (default: 10) |
| `GetPersonById` | Gets person by BusinessEntityID | BusinessEntityID |

### Sample Output

```
✅ Connected to AdventureWorks database successfully!
✅ Inserted person using stored procedure. New ID: 20778
📋 Latest 5 persons (via stored procedure):
ID: 20778, Name: Jane Marie Smith, Type: IN
ID: 20777, Name: John  Doe, Type: EM
...
```

## Code Structure

### Entity Model
```csharp
[Table("Person", Schema = "Person")]
public class Person
{
    [Key]
    public int BusinessEntityID { get; set; }
    public string PersonType { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    // ... other properties
}
```

### DbContext with Stored Procedures
```csharp
public async Task<int> InsertPersonAsync(string personType, string firstName, string lastName)
{
    var parameters = new[]
    {
        new SqlParameter("@PersonType", personType),
        // ... other parameters
    };
    
    await Database.ExecuteSqlRawAsync("EXEC [Person].[InsertPerson] ...", parameters);
    return (int)parameters[5].Value;
}
```

## Technologies Used

- **.NET 8.0** - Application framework
- **Entity Framework Core 9.0** - ORM
- **SQL Server** - Database
- **Microsoft.Data.SqlClient** - Database connectivity

## Database Schema

This application works with the AdventureWorks 2022 sample database:
- `Person.BusinessEntity` - Base entity table
- `Person.Person` - Person details table

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Resources

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [AdventureWorks Sample Database](https://docs.microsoft.com/en-us/sql/samples/adventureworks-install-configure)
- [SQL Server Stored Procedures](https://docs.microsoft.com/en-us/sql/relational-databases/stored-procedures/)

## Support

For questions or issues, please open an issue in this repository.
