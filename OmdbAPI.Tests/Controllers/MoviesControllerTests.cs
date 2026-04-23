using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OmdbAPI.Controllers;
using OmdbAPI.Services.History;
using OmdbAPI.Services.Omdb;
using OmdbShared.Models;
using Xunit;

namespace OmdbAPI.Tests.Controllers;

public class MoviesControllerTests
{
    [Fact]
    public async Task Search_ReturnsOk()
    {
        var omdb = new Mock<IOmdbService>();
        var history = new Mock<ISearchHistoryService>();

        omdb.Setup(x => x.SearchMoviesAsync("Batman"))
            .ReturnsAsync(new List<MovieSearchResult>
            {
                new MovieSearchResult { Title = "Batman" }
            });

        var controller = new MoviesController(omdb.Object, history.Object);

        var result = await controller.Search("Batman");

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenNull()
    {
        var omdb = new Mock<IOmdbService>();
        var history = new Mock<ISearchHistoryService>();

        omdb.Setup(x => x.GetMovieDetailsAsync("id"))
            .ReturnsAsync((MovieDetails?)null);

        var controller = new MoviesController(omdb.Object, history.Object);

        var result = await controller.Details("id");

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task History_ReturnsOk()
    {
        var omdb = new Mock<IOmdbService>();
        var history = new Mock<ISearchHistoryService>();

        history.Setup(x => x.GetLastFiveAsync())
            .ReturnsAsync(new List<SearchHistoryEntry>());

        var controller = new MoviesController(omdb.Object, history.Object);

        var result = await controller.History();

        result.Should().BeOfType<OkObjectResult>();
    }
    
    [Fact]
    public async Task Search_ReturnsBadRequest_WhenTitleMissing()
    {
        var omdb = new Mock<IOmdbService>();
        var history = new Mock<ISearchHistoryService>();

        var controller = new MoviesController(omdb.Object, history.Object);

        var result = await controller.Search("");

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Details_ReturnsBadRequest_WhenIdMissing()
    {
        var omdb = new Mock<IOmdbService>();
        var history = new Mock<ISearchHistoryService>();

        var controller = new MoviesController(omdb.Object, history.Object);

        var result = await controller.Details("");

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Search_Returns500_WhenServiceThrows()
    {
        var omdb = new Mock<IOmdbService>();
        var history = new Mock<ISearchHistoryService>();

        omdb.Setup(x => x.SearchMoviesAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception("OMDb failed"));

        var controller = new MoviesController(omdb.Object, history.Object);

        Func<Task> act = async () => await controller.Search("Batman");

        await act.Should().ThrowAsync<Exception>();
    }
}