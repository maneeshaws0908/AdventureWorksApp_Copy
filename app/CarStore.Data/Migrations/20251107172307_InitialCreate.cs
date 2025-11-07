using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarStore.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    Address = table.Column<string>(type: "TEXT", nullable: true),
                    City = table.Column<string>(type: "TEXT", nullable: true),
                    State = table.Column<string>(type: "TEXT", nullable: true),
                    ZipCode = table.Column<string>(type: "TEXT", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Sub = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Make = table.Column<string>(type: "TEXT", nullable: false),
                    Model = table.Column<string>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    VIN = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: true),
                    Mileage = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    BrandId = table.Column<int>(type: "INTEGER", nullable: false),
                    BodyTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    ConditionId = table.Column<int>(type: "INTEGER", nullable: false),
                    FuelTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_ReferenceData_BodyTypeId",
                        column: x => x.BodyTypeId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cars_ReferenceData_BrandId",
                        column: x => x.BrandId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cars_ReferenceData_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cars_ReferenceData_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    CarId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedDate", "Description", "IsActive", "ModifiedDate", "Name", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Japanese automotive manufacturer", true, null, "Toyota", "Brand" },
                    { 2, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Japanese automotive manufacturer", true, null, "Honda", "Brand" },
                    { 3, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "American automotive manufacturer", true, null, "Ford", "Brand" },
                    { 4, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "German luxury automotive manufacturer", true, null, "BMW", "Brand" },
                    { 5, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "German luxury automotive manufacturer", true, null, "Mercedes-Benz", "Brand" },
                    { 6, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Four-door passenger car", true, null, "Sedan", "BodyType" },
                    { 7, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Sport Utility Vehicle", true, null, "SUV", "BodyType" },
                    { 8, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Compact car with rear door", true, null, "Hatchback", "BodyType" },
                    { 9, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Two-door sports car", true, null, "Coupe", "BodyType" },
                    { 10, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9220), "Pickup truck", true, null, "Truck", "BodyType" },
                    { 11, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Brand new vehicle", true, null, "New", "Condition" },
                    { 12, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Like new condition", true, null, "Excellent", "Condition" },
                    { 13, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Minor wear and tear", true, null, "Good", "Condition" },
                    { 14, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Some visible wear", true, null, "Fair", "Condition" },
                    { 15, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Significant wear", true, null, "Poor", "Condition" },
                    { 16, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Regular gasoline engine", true, null, "Gasoline", "FuelType" },
                    { 17, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Diesel engine", true, null, "Diesel", "FuelType" },
                    { 18, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Gasoline-electric hybrid", true, null, "Hybrid", "FuelType" },
                    { 19, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Fully electric vehicle", true, null, "Electric", "FuelType" },
                    { 20, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9230), "Plug-in hybrid electric vehicle", true, null, "Plug-in Hybrid", "FuelType" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "BodyTypeId", "BrandId", "Color", "ConditionId", "CreatedDate", "Description", "FuelTypeId", "ImageUrl", "Make", "Mileage", "Model", "ModifiedDate", "Price", "Quantity", "VIN", "Year" },
                values: new object[,]
                {
                    { 1, 6, 1, "Silver", 11, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9400), "Reliable mid-size sedan", 16, null, "Toyota", 15000, "Camry", null, 28500m, 5, "1HGBH41JXMN109186", 2023 },
                    { 2, 6, 2, "Blue", 12, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9410), "Compact and fuel-efficient", 16, null, "Honda", 25000, "Civic", null, 24000m, 3, "2HGFC2F59NH123456", 2022 },
                    { 3, 10, 3, "Black", 11, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9410), "America's best-selling truck", 16, null, "Ford", 8000, "F-150", null, 35000m, 2, "1FTFW1ET5DFC12345", 2023 },
                    { 4, 7, 4, "White", 12, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9410), "Luxury SUV with premium features", 16, null, "BMW", 18000, "X5", null, 65000m, 1, "5UXCR6C05N0123456", 2022 },
                    { 5, 6, 5, "Gray", 13, new DateTime(2025, 11, 7, 17, 23, 7, 285, DateTimeKind.Utc).AddTicks(9410), "Luxury compact sedan", 16, null, "Mercedes-Benz", 32000, "C-Class", null, 45000m, 2, "WDDGF4HB1MR123456", 2021 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BodyTypeId",
                table: "Cars",
                column: "BodyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BrandId",
                table: "Cars",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_ConditionId",
                table: "Cars",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_FuelTypeId",
                table: "Cars",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Sub",
                table: "Customers",
                column: "Sub",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_CarId",
                table: "OrderItems",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "ReferenceData");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
