using Microsoft.EntityFrameworkCore;
using SampleASPWebAPI.AppContext;
using SampleASPWebAPI.Models;

namespace SampleASPWebAPI.Repositories;

public class CityRepository(AppDbContext dbContext)
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<City?> GetCity(string cityName)
    {
        City? city = await _dbContext.Cities.Where(city => city.CityName == cityName.ToUpper()).FirstOrDefaultAsync();
        return city;
    } 

    public async Task AddCity(City city)
    {
        _dbContext.Cities.Add(city);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateCity(City city)
    {
        City? existingCity = await _dbContext.Cities.Where(c => c.CityName == city.CityName.ToUpper()).FirstOrDefaultAsync();
        if (existingCity is not null)
        {
            existingCity.Latitude = city.Latitude;
            existingCity.Longitude = city.Longitude;
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task DeleteCity(string cityName)
    {
        City? existingCity = await _dbContext.Cities.Where(c => c.CityName == cityName.ToUpper()).FirstOrDefaultAsync();
        if (existingCity is not null)
        {
            _dbContext.Cities.Remove(existingCity);
            await _dbContext.SaveChangesAsync();
        }
    }
}