using System.Collections.Generic;
using System.Threading.Tasks;
using OmdbShared.Models;

namespace OmdbAPI.Services.Omdb;

public interface IOmdbService
{
    Task<List<MovieSearchResult>> SearchMoviesAsync(string title);
    Task<MovieDetails?> GetMovieDetailsAsync(string imdbId);
}