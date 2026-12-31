using System;
using System.Collections.Generic;
using System.Linq;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Organizer;

/// <summary>
/// Keeps this plugin's collections from being taken for TMDb ones. Jellyfin looks an unlocked collection up on TMDb by
/// name and keeps the id of whatever comes first, however unrelated. The TMDb Box Sets plugin then treats the collection
/// as its own, and deletes it because no movie in the library belongs to that TMDb collection.
/// </summary>
public static class TmdbGuard
{
    /// <summary>
    /// Whether <paramref name="tmdbId"/> really is these titles' TMDb collection: at least half of them belong to it.
    /// A rule can share its name with a collection TMDb Box Sets made ("Harry Potter"); that one must keep its id.
    /// </summary>
    public static bool IsGenuine(string tmdbId, IReadOnlyCollection<BaseItem> titles)
    {
        var members = titles.Count(t => string.Equals(t.GetProviderId(MetadataProvider.TmdbCollection), tmdbId, StringComparison.Ordinal));
        return members > 0 && members * 2 >= titles.Count;
    }

    /// <summary>Locks the collection against online lookups and removes a TMDb id that isn't its own.</summary>
    /// <returns>The id that was removed, or null.</returns>
    public static string? Protect(BaseItem box, IReadOnlyCollection<BaseItem> titles)
    {
        var id = box.GetProviderId(MetadataProvider.Tmdb);
        if (!string.IsNullOrEmpty(id) && IsGenuine(id, titles))
        {
            return null;
        }

        box.IsLocked = true;
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        box.ProviderIds.Remove(MetadataProvider.Tmdb.ToString());
        return id;
    }
}
