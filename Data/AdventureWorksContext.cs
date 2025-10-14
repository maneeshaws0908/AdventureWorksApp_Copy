using Microsoft.EntityFrameworkCore;
using AdventureWorksApp.Models;
using Microsoft.Data.SqlClient;

namespace AdventureWorksApp.Data
{
    public class AdventureWorksContext : DbContext
    {
        public DbSet<Person> Persons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Replace with your SQL Server connection details
            var connectionString = "Server=shmanee-sqlserver-db.c2bo0egmgcrj.us-east-1.rds.amazonaws.com;Database=AdventureWorks2019;User Id=admin;Password=<your-password>;TrustServerCertificate=true;";
            optionsBuilder.UseSqlServer(connectionString);
        }

        // Stored procedure methods
        public async Task<int> InsertPersonAsync(string personType, string firstName, string lastName, string? title = null, string? middleName = null)
        {
            var parameters = new[]
            {
                new SqlParameter("@PersonType", personType),
                new SqlParameter("@Title", title ?? (object)DBNull.Value),
                new SqlParameter("@FirstName", firstName),
                new SqlParameter("@MiddleName", middleName ?? (object)DBNull.Value),
                new SqlParameter("@LastName", lastName),
                new SqlParameter("@NewPersonID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output }
            };

            await Database.ExecuteSqlRawAsync("EXEC [Person].[InsertPerson] @PersonType, @Title, @FirstName, @MiddleName, @LastName, @NewPersonID OUTPUT", parameters);
            
            return (int)parameters[5].Value;
        }

        public async Task<List<Person>> GetPersonsAsync(int topCount = 10)
        {
            var parameter = new SqlParameter("@TopCount", topCount);
            return await Persons.FromSqlRaw("EXEC [Person].[GetPersons] @TopCount", parameter).ToListAsync();
        }

        public async Task<Person?> GetPersonByIdAsync(int businessEntityId)
        {
            var parameter = new SqlParameter("@BusinessEntityID", businessEntityId);
            var result = await Persons.FromSqlRaw("EXEC [Person].[GetPersonById] @BusinessEntityID", parameter).ToListAsync();
            return result.FirstOrDefault();
        }
    }
}
