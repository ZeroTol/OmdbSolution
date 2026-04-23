using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OmdbAPI.Data;
using OmdbShared.Models;

namespace OmdbAPI.Services.History;

public class SearchHistoryService : ISearchHistoryService
{
    private readonly AppDbContext _db;

    public SearchHistoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddQueryAsync(string query, int resultsCount)
    {
        var existing = await _db.SearchHistory
            .FirstOrDefaultAsync(x => x.Query == query);

        if (existing is null)
        {
            _db.SearchHistory.Add(new SearchHistoryEntry
            {
                Query = query,
                Timestamp = DateTime.UtcNow,
                ResultsCount = resultsCount
            });
        }
        else
        {
            existing.Timestamp = DateTime.UtcNow;
            existing.ResultsCount = resultsCount;
        }

        await _db.SaveChangesAsync();
    }

    public async Task<List<SearchHistoryEntry>> GetLastFiveAsync()
    {
        return await _db.SearchHistory
            .OrderByDescending(x => x.Timestamp)
            .Take(5)
            .ToListAsync();
    }
}