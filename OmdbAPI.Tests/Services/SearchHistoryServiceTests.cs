using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OmdbAPI.Data;
using OmdbAPI.Services.History;
using OmdbShared.Models;

namespace OmdbAPI.Tests.Services;

public class SearchHistoryService : ISearchHistoryService
{
    private readonly AppDbContext _db;

    public SearchHistoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddQueryAsync(string query, int resultsCount)
    {
        // Ignore empty or whitespace
        if (string.IsNullOrWhiteSpace(query))
            return;

        query = query.Trim();

        // Add new entry
        _db.SearchHistory.Add(new SearchHistoryEntry
        {
            Query = query,
            Timestamp = DateTime.UtcNow,
            ResultsCount = resultsCount
        });

        await _db.SaveChangesAsync();

        // Keep only last 5
        var all = await _db.SearchHistory
            .OrderByDescending(x => x.Timestamp)
            .ToListAsync();

        if (all.Count > 5)
        {
            var toRemove = all.Skip(5);
            _db.SearchHistory.RemoveRange(toRemove);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<List<SearchHistoryEntry>> GetLastFiveAsync()
    {
        return await _db.SearchHistory
            .OrderByDescending(x => x.Timestamp)
            .Take(5)
            .ToListAsync();
    }
}