using AdventureWorksApp.Data;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorksApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using var context = new AdventureWorksContext();

            // Test connection
            try
            {
                await context.Database.CanConnectAsync();
                Console.WriteLine("✅ Connected to AdventureWorks database successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Connection failed: {ex.Message}");
                Console.WriteLine("Please update the connection string in AdventureWorksContext.cs");
                return;
            }

            // Insert new person using stored procedure
            await InsertPersonWithStoredProcedure(context);

            // Retrieve persons using stored procedure
            await RetrievePersonsWithStoredProcedure(context);

            // Get specific person by ID using stored procedure
            await GetPersonByIdWithStoredProcedure(context, 1);
        }

        static async Task InsertPersonWithStoredProcedure(AdventureWorksContext context)
        {
            try
            {
                var newPersonId = await context.InsertPersonAsync(
                    personType: "IN",
                    firstName: "Jane",
                    lastName: "Smith",
                    title: "Ms.",
                    middleName: "Marie"
                );

                Console.WriteLine($"✅ Inserted person using stored procedure. New ID: {newPersonId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Insert failed: {ex.Message}");
            }
        }

        static async Task RetrievePersonsWithStoredProcedure(AdventureWorksContext context)
        {
            try
            {
                var persons = await context.GetPersonsAsync(5);

                Console.WriteLine("\n📋 Latest 5 persons (via stored procedure):");
                foreach (var person in persons)
                {
                    Console.WriteLine($"ID: {person.BusinessEntityID}, Name: {person.FirstName} {person.MiddleName} {person.LastName}, Type: {person.PersonType}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Retrieve failed: {ex.Message}");
            }
        }

        static async Task GetPersonByIdWithStoredProcedure(AdventureWorksContext context, int personId)
        {
            try
            {
                var person = await context.GetPersonByIdAsync(personId);

                if (person != null)
                {
                    Console.WriteLine($"\n👤 Person details (ID: {personId}):");
                    Console.WriteLine($"Name: {person.FirstName} {person.MiddleName} {person.LastName}");
                    Console.WriteLine($"Type: {person.PersonType}, Title: {person.Title}");
                }
                else
                {
                    Console.WriteLine($"\n❌ Person with ID {personId} not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Get person by ID failed: {ex.Message}");
            }
        }
    }
}
