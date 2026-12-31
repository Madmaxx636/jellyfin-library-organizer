using System.Collections.Generic;
using System.Linq;
using Jellyfin.Plugin.Organizer;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Model.Entities;
using Xunit;

namespace Jellyfin.Plugin.Organizer.Tests;

public class TmdbGuardTests
{
    private static List<BaseItem> Movies(params string?[] collections) => collections.Select(c =>
    {
        var m = new Movie();
        if (c is not null) m.SetProviderId(MetadataProvider.TmdbCollection, c);
        return (BaseItem)m;
    }).ToList();

    private static BoxSet Box(string? tmdb)
    {
        var b = new BoxSet { Name = "The 1990s" };
        b.ProviderIds["LibraryOrganizerArt"] = "hash";
        if (tmdb is not null) b.SetProviderId(MetadataProvider.Tmdb, tmdb);
        return b;
    }

    [Fact]
    public void AnUnrelatedIdIsRemovedAndTheCollectionLocked()
    {
        var box = Box("734521");
        Assert.Equal("734521", TmdbGuard.Protect(box, Movies("10", null, "20")));
        Assert.False(box.HasProviderId(MetadataProvider.Tmdb));
        Assert.True(box.IsLocked);
        Assert.Equal("hash", box.ProviderIds["LibraryOrganizerArt"]);
    }

    [Fact]
    public void AFewTitlesFromThatCollectionDontMakeItGenuine()
    {
        var box = Box("10");
        Assert.Equal("10", TmdbGuard.Protect(box, Movies("10", "10", null, "20", null)));
    }

    [Fact]
    public void ARealTmdbCollectionIsLeftAlone()
    {
        var box = Box("1241");
        Assert.Null(TmdbGuard.Protect(box, Movies("1241", "1241", "1241", null)));
        Assert.Equal("1241", box.GetProviderId(MetadataProvider.Tmdb));
        Assert.False(box.IsLocked);
    }

    [Fact]
    public void ACollectionWithNoIdIsLockedSoItNeverGetsOne()
    {
        var box = Box(null);
        Assert.Null(TmdbGuard.Protect(box, Movies("10", null)));
        Assert.True(box.IsLocked);
    }
}
