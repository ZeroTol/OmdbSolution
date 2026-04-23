using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using OmdbShared.Models;

namespace OmdbAPI.Services.Omdb;

public class OmdbService : IOmdbService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public OmdbService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient("omdb");
        _apiKey = config["Omdb:ApiKey"]
                  ?? throw new InvalidOperationException("OMDb API key is missing.");
    }

    public async Task<List<MovieSearchResult>> SearchMoviesAsync(string title)
    {
        var url = $"?apikey={_apiKey}&s={Uri.EscapeDataString(title)}";

        HttpResponseMessage httpResponse;

        try
        {
            httpResponse = await _httpClient.GetAsync(url);
        }
        catch
        {
            return new List<MovieSearchResult>();
        }

        if (!httpResponse.IsSuccessStatusCode)
            return new List<MovieSearchResult>();

        var response = await httpResponse.Content.ReadFromJsonAsync<OmdbApiResponse>();

        if (response == null || response.Response == "False" || response.Search == null)
            return new List<MovieSearchResult>();

        return response.Search
            .Select(x => new MovieSearchResult
            {
                Title = x.Title,
                Year = x.Year,
                ImdbId = x.ImdbId,
                Poster = x.Poster
            })
            .ToList();
    }

    public async Task<MovieDetails?> GetMovieDetailsAsync(string imdbId)
    {
        var url = $"?apikey={_apiKey}&i={Uri.EscapeDataString(imdbId)}&plot=full";

        HttpResponseMessage httpResponse;

        try
        {
            httpResponse = await _httpClient.GetAsync(url);
        }
        catch
        {
            return null;
        }

        if (!httpResponse.IsSuccessStatusCode)
            return null;

        var response = await httpResponse.Content.ReadFromJsonAsync<OmdbApiResponse>();

        if (response == null || response.Response == "False")
            return null;

        return new MovieDetails
        {
            Title = response.Title,
            Year = response.Year,
            Plot = response.Plot,
            Poster = response.Poster,
            Rated = response.Rated,
            Runtime = response.Runtime,
            Genre = response.Genre,
            Director = response.Director,
            Writer = response.Writer,
            Actors = response.Actors,
            Language = response.Language,
            Country = response.Country,
            Awards = response.Awards,
            Ratings = response.Ratings,
            Metascore = response.Metascore,
            ImdbRating = response.ImdbRating,
            ImdbVotes = response.ImdbVotes
        };
    }
}