using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using OmdbAPI.Services.Omdb;
using Xunit;


namespace OmdbAPI.Tests.Services;

public class OmdbServiceTests
{
    private IOmdbService CreateService(string json, HttpStatusCode status = HttpStatusCode.OK)
    {
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = status,
                Content = new StringContent(json)
            });

        var clientFactory = new Mock<IHttpClientFactory>();
        clientFactory.Setup(x => x.CreateClient("omdb"))
            .Returns(new HttpClient(handler.Object)
            {
                BaseAddress = new Uri("https://fake.omdb/")
            });

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Omdb:ApiKey", "123" }
            })
            .Build();

        return new OmdbService(clientFactory.Object, config);
    }

    [Fact]
    public async Task SearchMoviesAsync_ReturnsMovies()
    {
        var json = """
        {
            "Search": [
                { "Title": "Batman", "Year": "1989", "imdbID": "tt0096895", "Poster": "url" }
            ],
            "Response": "True"
        }
        """;

        var service = CreateService(json);

        var result = await service.SearchMoviesAsync("Batman");

        result.Should().HaveCount(1);
        result[0].Title.Should().Be("Batman");
    }

    [Fact]
    public async Task GetMovieDetailsAsync_ReturnsDetails()
    {
        var json = """
        {
            "Title": "Batman",
            "Year": "1989",
            "Plot": "Some plot",
            "Poster": "url",
            "imdbRating": "7.5",
            "Response": "True"
        }
        """;

        var service = CreateService(json);

        var result = await service.GetMovieDetailsAsync("tt0096895");

        result.Should().NotBeNull();
        result!.Title.Should().Be("Batman");
    }
    
    [Fact]
    public async Task SearchMoviesAsync_ReturnsEmptyList_WhenResponseFalse()
    {
        var json = """{ "Response": "False" }""";
        var service = CreateService(json);

        var result = await service.SearchMoviesAsync("Batman");

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetMovieDetailsAsync_ReturnsNull_WhenResponseFalse()
    {
        var json = """{ "Response": "False" }""";
        var service = CreateService(json);

        var result = await service.GetMovieDetailsAsync("id");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchMoviesAsync_ReturnsEmptyList_WhenHttpError()
    {
        var service = CreateService("{}", HttpStatusCode.InternalServerError);

        var result = await service.SearchMoviesAsync("Batman");

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetMovieDetailsAsync_ReturnsNull_WhenHttpError()
    {
        var service = CreateService("{}", HttpStatusCode.BadRequest);

        var result = await service.GetMovieDetailsAsync("id");

        result.Should().BeNull();
    }
}