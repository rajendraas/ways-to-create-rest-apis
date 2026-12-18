
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SampleASPWebAPI.Models;

[Table("cities")]
public class City
{
    [Key]
    [Column("city")]
    public required string CityName {get; set;}

    [Column("lat")]
    public required string Latitude {get; set;}

    [Column("lng")]
    public required string Longitude {get; set;}
}