namespace CountryWebAPI.Data.Entities
{
    public class Country
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
