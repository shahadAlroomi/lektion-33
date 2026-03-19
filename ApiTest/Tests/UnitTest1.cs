using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

public class WebApiTests : IClassFixture<WebApplicationFactory<IApiMarker>>
{

    readonly HttpClient _client;

    public WebApiTests (WebApplicationFactory<IApiMarker> factory)
    {
    _client = factory.CreateClient();
    }
    [Fact]
    public async Task GetWeartherForcastReturOk()
    
    {
        //Act 
        var respone = await _client.GetAsync("/weatherforecast");

        //assert
        Assert.Equal(HttpStatusCode.OK,respone.StatusCode);

    }
}
