using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using OmdbAPI.Data;
using OmdbShared.Models;
using FluentAssertions;
using Xunit;

namespace OmdbAPI.Tests.Data;

public class AppDbContextTests
{
    [Fact]
    public void SearchHistory_HasKey_Id()
    {
        var model = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("test")
            .Options;

        using var db = new AppDbContext(model);

        var entity = db.Model.FindEntityType(typeof(SearchHistoryEntry));

        Debug.Assert(entity != null, nameof(entity) + " != null");
        entity.FindPrimaryKey()!.Properties[0].Name.Should().Be("Id");
    }

    [Fact]
    public void SearchHistory_Query_IsRequired()
    {
        var model = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("test")
            .Options;

        using var db = new AppDbContext(model);

        var entity = db.Model.FindEntityType(typeof(SearchHistoryEntry));

        Debug.Assert(entity != null, nameof(entity) + " != null");
        entity.FindProperty("Query")!.IsNullable.Should().BeFalse();
    }
}