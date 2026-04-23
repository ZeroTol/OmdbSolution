using System.Collections.Generic;
using OmdbShared.Models;

namespace OmdbBlazor.Services;

public class SearchStateService
{
    public string? LastQuery { get; set; }
    public List<MovieSearchResult>? LastResults { get; set; }
}