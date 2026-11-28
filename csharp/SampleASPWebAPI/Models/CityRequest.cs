using System.ComponentModel.DataAnnotations;

namespace SampleASPWebAPI.Models;

public record CityRequest
{
    [Required(ErrorMessage = "City name is required.")]
    public required string CityName {get; set;}

    [Required(ErrorMessage = "City latitude is required.")]
    [RegularExpression(@"^-?([0-8]?[0-9]|90)(\.[0-9]{1,10})$", 
        ErrorMessage = "The latitude is invalid.")]
    public required string Latitude {get; set;}

    [Required(ErrorMessage = "City longitude is required.")]
    [RegularExpression(@"^-?([0-9]{1,2}|1[0-7][0-9]|180)(\.[0-9]{1,10})$", 
        ErrorMessage = "The longitude is invalid.")]
    public required string Longitude {get; set;}
}