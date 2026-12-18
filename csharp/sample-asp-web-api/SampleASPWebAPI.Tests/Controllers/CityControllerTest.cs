using Xunit;
using FakeItEasy;
using Microsoft.EntityFrameworkCore;
using SampleASPWebAPI.Controllers;
using SampleASPWebAPI.Services;
using SampleASPWebAPI.Repositories;
using SampleASPWebAPI.AppContext;

namespace SampleASPWebAPI.Tests.Controllers;

public class CityControllerTest
{

    private readonly CityService _cityService;
    private readonly CityController _cityController;

    public CityControllerTest()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new AppDbContext(options);
        var dummyRepository = A.Fake<CityRepository>(
            options => options.WithArgumentsForConstructor(
                () => new CityRepository(dbContext)
            )
        );
        _cityService = A.Fake<CityService>(
            options => options.WithArgumentsForConstructor(
                () => new CityService(dummyRepository)
            )
        );
        _cityController = new CityController(_cityService);
    }

    [Fact]
    public void TestGetCityDetails()
    {
        
    }
}