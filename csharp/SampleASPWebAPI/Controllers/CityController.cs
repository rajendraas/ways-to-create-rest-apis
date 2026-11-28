using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SampleASPWebAPI.Models;
using SampleASPWebAPI.Services;

namespace SampleASPWebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CityController: ControllerBase
{

    private readonly CityService _cityService;

    public CityController(
        CityService cityService
    )
    {
        _cityService = cityService;
    }

    [HttpGet("{cityName}")]
    public async Task<ActionResult<City>> GetCityResponse(string cityName)
    {
        var city = await _cityService.GetCityDetails(cityName);
        if (city is null)
        {
            return NotFound();
        }
        return Ok(city);
    }

    [HttpPost]
    public async Task<IActionResult> AddCity(CityRequest cityRequest)
    {
        await _cityService.AddCity(cityRequest);
        return Created();
    }

    [HttpPut("{cityName}")]
    public async Task<IActionResult> UpdateCity(string cityName, UpdateCityRequest updateCityRequest)
    {
        await _cityService.UpdateCity(cityName, updateCityRequest);
        return NoContent();
    }

    [HttpDelete("{cityName}")]
    public async Task<IActionResult> DeleteCity(string cityName)
    {
        await _cityService.DeleteCity(cityName);
        return NoContent();
    }
}