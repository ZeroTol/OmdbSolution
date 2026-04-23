using System.Collections.Generic;
using System.Threading.Tasks;
using OmdbShared.Models;

namespace OmdbAPI.Services.History;

public interface ISearchHistoryService
{
    Task AddQueryAsync(string query, int resultsCount);
    Task<List<SearchHistoryEntry>> GetLastFiveAsync();
}