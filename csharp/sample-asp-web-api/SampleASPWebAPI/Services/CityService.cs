using SampleASPWebAPI.Models;
using SampleASPWebAPI.Repositories;

namespace SampleASPWebAPI.Services;

public class CityService(CityRepository cityRepository)
{

    private readonly CityRepository _cityRepository = cityRepository;

    public async Task<City?> GetCityCoordinates(string cityName)
    {
        return await _cityRepository.GetCity(cityName: cityName);
    }

    public async Task<CityResponse?> GetCityDetails(string cityName)
    {
        City? city = await GetCityCoordinates(cityName: cityName);
        if (city is null)
        {
            return null;
        }
        return new CityResponse(
            CityName: city.CityName,
            Latitude: city.Latitude,
            Longitude: city.Longitude,
            SunriseAndSunset: "",
            Weather: ""
        );
    }

    public async Task AddCity(CityRequest cityRequest)
    {
        City? existingCity = await GetCityCoordinates(cityName: cityRequest.CityName);
        if (existingCity is null)
        {
            City city = new City{
                CityName = cityRequest.CityName.ToUpper(),
                Latitude = cityRequest.Latitude,
                Longitude = cityRequest.Longitude
            };
            await _cityRepository.AddCity(city);
        }
    }

    public async Task UpdateCity(string cityName, UpdateCityRequest updateCityRequest)
    {
        City? existingCity = await GetCityCoordinates(cityName: cityName);
        if (existingCity is not null)
        {
            City city = new City{
                CityName = cityName.ToUpper(),
                Latitude = updateCityRequest.Latitude,
                Longitude = updateCityRequest.Longitude
            };
            await _cityRepository.UpdateCity(city);
        }
    }

    public async Task DeleteCity(string cityName)
    {
        await _cityRepository.DeleteCity(cityName);
    }
}