using System;

namespace OmdbShared.Models;

public class SearchHistoryEntry
{
    public int Id { get; set; }
    public string Query { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    
    public int ResultsCount { get; set; }
}