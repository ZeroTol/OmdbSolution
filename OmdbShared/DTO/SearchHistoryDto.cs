using System.Collections.Generic;
using OmdbShared.Models;

namespace OmdbShared.DTO;

public class SearchHistoryDto
{
    public List<SearchHistoryEntry> Items { get; set; } = [];
}