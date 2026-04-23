using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using OmdbShared.Models;

namespace OmdbBlazor.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<(List<MovieSearchResult> Data, string? Error)> SearchAsync(string title)
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<MovieSearchResult>>(
                $"api/movies/search?title={Uri.EscapeDataString(title)}"
            );

            return (result ?? new List<MovieSearchResult>(), null);
        }
        catch (Exception ex)
        {
            return (new List<MovieSearchResult>(), $"Search error: {ex.Message}");
        }
    }

    public async Task<(MovieDetails? Data, string? Error)> GetDetailsAsync(string imdbId)
    {
        try
        {
            var result = await _http.GetFromJsonAsync<MovieDetails>(
                $"api/movies/details?id={imdbId}"
            );

            return (result, result is null ? "Title not found." : null);
        }
        catch (Exception ex)
        {
            return (null, $"Loading error: {ex.Message}");
        }
    }

    public async Task<(List<SearchHistoryEntry> Data, string? Error)> GetHistoryAsync()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<SearchHistoryEntry>>(
                "api/movies/history"
            );

            return (result ?? new List<SearchHistoryEntry>(), null);
        }
        catch (Exception ex)
        {
            return (new List<SearchHistoryEntry>(), $"Loading error: {ex.Message}");
        }
    }
}