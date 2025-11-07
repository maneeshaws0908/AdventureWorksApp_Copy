namespace CarStore.Domain.ReferenceData
{
    public class ReferenceDataItem : Entity
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
