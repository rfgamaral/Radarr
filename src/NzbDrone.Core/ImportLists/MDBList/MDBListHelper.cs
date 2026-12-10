using System;
using System.Text.RegularExpressions;
using NzbDrone.Common.Extensions;

namespace NzbDrone.Core.ImportLists.MDBList
{
    public static class MDBListHelper
    {
        public const string WatchlistPath = "watchlist";

        private static readonly Regex ListUrlRegex = new(@"(?:^|/)lists/(?<user>[^/?#\s]+)/(?<slug>[^/?#\s]+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex WatchlistUrlRegex = new(@"^(?:https?://(?:www\.)?mdblist\.com/)?(?:@[^/?#\s]+/)?watchlist/?(?:[?#].*)?$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string GetListPath(string list)
        {
            if (list.IsNullOrWhiteSpace())
            {
                return null;
            }

            if (WatchlistUrlRegex.IsMatch(list.Trim()))
            {
                return WatchlistPath;
            }

            var match = ListUrlRegex.Match(list);

            if (!match.Success)
            {
                return null;
            }

            return $"lists/{Uri.EscapeDataString(Uri.UnescapeDataString(match.Groups["user"].Value))}/{Uri.EscapeDataString(Uri.UnescapeDataString(match.Groups["slug"].Value))}";
        }
    }
}
