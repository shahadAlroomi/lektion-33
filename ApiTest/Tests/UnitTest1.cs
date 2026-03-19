using System.ComponentModel;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text.Json;

namespace Tests;

public class WebApiTests : IClassFixture<WebApplicationFactory<Program>>
{

    readonly HttpClient _client;

    public WebApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }
    [Fact]
    public async Task GetWeartherForcastReturOk()

    {
        //Act 
        var respone = await _client.GetAsync("/weatherforecast");

        //assert
        Assert.Equal(HttpStatusCode.OK, respone.StatusCode);

    }

    [Fact]
    public async Task GetWeartherForcastWithIdReturOk()

    {
        //Act 
        var respone = await _client.GetAsync("/weatherforecast/3");

        //assert
        Assert.Equal(HttpStatusCode.OK, respone.StatusCode);
    }

    [Fact]
    public async Task GetWeartherForcastWithIdReturNotFound()

    {
        //Act 
        var respone = await _client.GetAsync("/weatherforecast/999");

        //assert
        Assert.Equal(HttpStatusCode.NotFound, respone.StatusCode);

    }

    [Fact]

    public async Task GetWeartherForcastWithData()

    {
        //Act 

        string response = await _client.GetStringAsync("/weatherforecast");

        JsonDocument json = JsonDocument.Parse(response);

       var results = json.RootElement
       .EnumerateArray()
       .Select(e => e.TryGetProperty("TemperatureC" , out _));

       Assert.DoesNotContain(false,results);

    }



}
