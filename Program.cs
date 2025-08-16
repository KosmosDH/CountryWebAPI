using CountryWebAPI.Data;
using CountryWebAPI.Data.Entities;
using CountryWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CountryWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ApplicationDbContext>();

            var app = builder.Build();

            app.MapGet("/countries", ([FromServices] ApplicationDbContext database) => 
            {
                IList<Country> countries = database.Country.ToList();
                return Results.Ok(countries);
            });
            app.MapGet("/countries/{id:int}", ([FromServices] ApplicationDbContext database, [FromRoute] int id) =>
            {
                Country? country = database.Country.Find(id);

                if (country == null)
                    return Results.NotFound();
                return Results.Ok(country);
            });

            app.MapPost("/countries", ([FromServices] ApplicationDbContext database, CountryDTO countryDto) =>
            {
                if (string.IsNullOrWhiteSpace(countryDto.Code))
                    return Results.BadRequest("Incorrect code");

                if (string.IsNullOrWhiteSpace(countryDto.Name))
                    return Results.BadRequest("Incorrect name");

                Country country = new Country()
                {
                    Code = countryDto.Code,
                    Name = countryDto.Name
                };

                database.Country.Add(country);

                try
                {
                    database.SaveChanges();
                }
                catch (Exception exception) when (exception is DbUpdateException or DbUpdateConcurrencyException)
                {
                    return Results.Problem(
                        title: "Failed to create new country",
                        statusCode: StatusCodes.Status500InternalServerError
                    );
                }

                return Results.Ok(country);
            });

            app.MapGet("/cities", ([FromServices] ApplicationDbContext database) =>
            {
                IList<City> cities = database.City.ToList();
                return Results.Ok(cities);
            });
            app.MapGet("/cities/{id:int}", ([FromServices] ApplicationDbContext database, [FromRoute] int id) =>
            {
                City? city = database.City.Find(id);

                if (city == null)
                    return Results.NotFound();
                return Results.Ok(city);
            });
            app.MapPost("/cities", ([FromServices] ApplicationDbContext database, CityDTO cityDto) =>
            {
                if (string.IsNullOrWhiteSpace(cityDto.Code))
                    return Results.BadRequest("Incorrect code");

                if (string.IsNullOrWhiteSpace(cityDto.Name))
                    return Results.BadRequest("Incorrect name");

                City city = new City()
                {
                    Code = cityDto.Code,
                    Name = cityDto.Name
                };

                database.City.Add(city);

                try
                {
                    database.SaveChanges();
                }
                catch (Exception exception) when (exception is DbUpdateException or DbUpdateConcurrencyException)
                {
                    return Results.Problem(
                        title: "Failed to create new city",
                        statusCode: StatusCodes.Status500InternalServerError
                    );
                }

                return Results.Ok(city);
            });


            app.Run();
        }
    }
}
