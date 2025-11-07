namespace CarStore.Domain.Cars
{
    public class CarFilters
    {
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? BrandId { get; set; }
        public int? BodyTypeId { get; set; }
        public int? ConditionId { get; set; }
        public int? FuelTypeId { get; set; }
        public int? MaxMileage { get; set; }
        public string? Color { get; set; }
        public bool? InStockOnly { get; set; }
    }
}
