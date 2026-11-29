using System;
using System.Linq;

namespace PatreonDownloader.Implementation
{
    /// <summary>
    /// Helper used to identify identical Patreon files by their download urls
    /// </summary>
    public static class PatreonFileHashHelper
    {
        /// <summary>
        /// Extract the file hash from a Patreon download url.
        /// Patreon file urls contain the MD5 hash of the file as one of the path segments
        /// (e.g. https://c10.patreonusercontent.com/4/patreon-media/p/post/123/0123456789abcdef0123456789abcdef/eyJ.../1.png?token-time=...),
        /// so the same file has the same hash even when it is referenced through different urls.
        /// </summary>
        /// <param name="url">Download url</param>
        /// <returns>Lowercase file hash, or null if the url does not contain one</returns>
        public static string GetFileHash(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            string path = url.Split('?', '#')[0];

            // The hash is usually close to the end of the path, so search from the end
            foreach (string segment in path.Split('/').Reverse())
            {
                if (segment.Length == 32 && segment.All(Uri.IsHexDigit))
                    return segment.ToLowerInvariant();
            }

            return null;
        }

        /// <summary>
        /// Check if two download urls point to the same file
        /// </summary>
        /// <returns>True if both urls contain the same file hash or are identical</returns>
        public static bool IsSameFile(string firstUrl, string secondUrl)
        {
            if (string.IsNullOrWhiteSpace(firstUrl) || string.IsNullOrWhiteSpace(secondUrl))
                return false;

            if (string.Equals(firstUrl, secondUrl, StringComparison.Ordinal))
                return true;

            string firstHash = GetFileHash(firstUrl);
            return firstHash != null && firstHash == GetFileHash(secondUrl);
        }
    }
}
