using CountryWebAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CountryWebAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public DbSet<City> City { get; set; }
        public DbSet<Country> Country { get; set; }
        
        public ApplicationDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
                return;

            string? connectionString = _configuration.GetConnectionString("Default");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new MissingFieldException("Failed to get Default connection string");

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
