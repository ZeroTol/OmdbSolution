using System.Collections.Generic;

namespace OmdbShared.Models;

public class OmdbApiResponse
{
    // Search results (used when Response = "True" and Search exists)
    public List<OmdbItem>? Search { get; set; }

    // Movie details fields
    public string? Title { get; set; }
    public string? Year { get; set; }
    public string? Rated { get; set; }
    public string? Runtime { get; set; }
    public string? Genre { get; set; }
    public string? Director { get; set; }
    public string? Writer { get; set; }
    public string? Actors { get; set; }
    public string? Language { get; set; }
    public string? Country { get; set; }
    public string? Awards { get; set; }
    public List<Rating>? Ratings { get; set; }
    public string? Metascore { get; set; }

    // OMDb uses lowercase JSON keys: "imdbRating", "imdbVotes"
    public string? ImdbRating { get; set; }
    public string? ImdbVotes { get; set; }

    public string? Plot { get; set; }
    public string? Poster { get; set; }

    // OMDb status field: "True" or "False"
    public string? Response { get; set; }
}