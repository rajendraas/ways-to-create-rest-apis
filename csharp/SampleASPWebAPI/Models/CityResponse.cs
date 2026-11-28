namespace SampleASPWebAPI.Models;

public record CityResponse(
    string CityName,
    string Latitude,
    string Longitude,
    object SunriseAndSunset,
    object Weather
) {}