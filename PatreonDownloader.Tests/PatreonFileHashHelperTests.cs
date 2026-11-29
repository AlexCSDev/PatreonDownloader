using PatreonDownloader.Implementation;
using Xunit;

namespace PatreonDownloader.Tests
{
    public class PatreonFileHashHelperTests
    {
        private const string PostFileUrl =
            "https://c10.patreonusercontent.com/4/patreon-media/p/post/123456/0123456789abcdef0123456789abcdef/eyJ3IjoxMDgwfQ%3D%3D/1.png?token-time=1700000000&token-hash=abc";
        private const string MediaUrl =
            "https://c10.patreonusercontent.com/4/patreon-media/p/post/123456/0123456789ABCDEF0123456789ABCDEF/eyJhIjoxLCJwIjoxfQ%3D%3D/1.png?token-time=1800000000&token-hash=def";
        private const string OtherMediaUrl =
            "https://c10.patreonusercontent.com/4/patreon-media/p/post/123456/fedcba9876543210fedcba9876543210/eyJhIjoxLCJwIjoxfQ%3D%3D/2.png?token-time=1800000000&token-hash=ghi";

        [Fact]
        public void GetFileHash_UrlContainsHash_ReturnsLowercaseHash()
        {
            Assert.Equal("0123456789abcdef0123456789abcdef", PatreonFileHashHelper.GetFileHash(MediaUrl));
        }

        [Theory]
        [InlineData("https://www.patreon.com/media-u/Z0FBQUFBQmhXZDd3LXMwN0lJUFdVYTVIMEY1OGxzZTgwaFpQcW5TMk5WQVgxd2JVRFZvRXhjMjQ2V09oTW51eUpLQzIyOW1TdHRzYkY2Uk4yclAwX0VsSXBPMFZsNTBTcmZoaGx4OXJkR1Zham1CYl9fOWNVb3AzZGN1Wl9FMmNzcmIxc3hDek4xcHNuRV92LUVqQ0JESE4tcVBNYzlxYkRnWQ1=")]
        [InlineData("https://stream.mux.com/abcdef.m3u8?token=0123456789abcdef0123456789abcdef")]
        [InlineData("https://example.com/files/zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz/1.png")]
        [InlineData("")]
        [InlineData(null)]
        public void GetFileHash_UrlWithoutHash_ReturnsNull(string url)
        {
            Assert.Null(PatreonFileHashHelper.GetFileHash(url));
        }

        [Fact]
        public void IsSameFile_DifferentUrlsWithSameHash_ReturnsTrue()
        {
            Assert.True(PatreonFileHashHelper.IsSameFile(PostFileUrl, MediaUrl));
        }

        [Fact]
        public void IsSameFile_DifferentHashes_ReturnsFalse()
        {
            Assert.False(PatreonFileHashHelper.IsSameFile(PostFileUrl, OtherMediaUrl));
        }

        [Fact]
        public void IsSameFile_IdenticalUrlsWithoutHash_ReturnsTrue()
        {
            Assert.True(PatreonFileHashHelper.IsSameFile("https://example.com/file.png", "https://example.com/file.png"));
        }

        [Fact]
        public void IsSameFile_DifferentUrlsWithoutHash_ReturnsFalse()
        {
            Assert.False(PatreonFileHashHelper.IsSameFile("https://example.com/a.png", "https://example.com/b.png"));
        }

        [Fact]
        public void IsSameFile_MissingUrl_ReturnsFalse()
        {
            Assert.False(PatreonFileHashHelper.IsSameFile(null, MediaUrl));
            Assert.False(PatreonFileHashHelper.IsSameFile(MediaUrl, ""));
        }
    }
}
