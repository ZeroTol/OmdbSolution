using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OmdbAPI.Services.History;
using OmdbAPI.Services.Omdb;
using OmdbShared.Models;

namespace OmdbAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IOmdbService _omdb;
    private readonly ISearchHistoryService _history;

    public MoviesController(IOmdbService omdb, ISearchHistoryService history)
    {
        _omdb = omdb;
        _history = history;
    }

    // ---------------------------------------------------------
    // SEARCH MOVIES
    // GET: /api/movies/search?title=Batman
    // ---------------------------------------------------------
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return BadRequest("Title is required.");

        var results = await _omdb.SearchMoviesAsync(title);

        // Save search history with results count
        await _history.AddQueryAsync(title, results.Count);

        return Ok(results);
    }

    // ---------------------------------------------------------
    // MOVIE DETAILS
    // GET: /api/movies/details?id=tt1234567
    // ---------------------------------------------------------
    [HttpGet("details")]
    public async Task<IActionResult> Details([FromQuery] string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest("Movie ID is required.");

        var details = await _omdb.GetMovieDetailsAsync(id);

        if (details is null)
            return NotFound();

        return Ok(details);
    }

    // ---------------------------------------------------------
    // SEARCH HISTORY (last 5)
    // GET: /api/movies/history
    // ---------------------------------------------------------
    [HttpGet("history")]
    public async Task<IActionResult> History()
    {
        var history = await _history.GetLastFiveAsync();
        return Ok(history);
    }
}