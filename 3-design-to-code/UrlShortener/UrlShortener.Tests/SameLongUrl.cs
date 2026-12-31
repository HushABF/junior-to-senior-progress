using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class SameLongUrlTest
{
    [Fact]
    public void LongUrl_ShortenTwice_ShouldSameResult()
    {
        var repo = new InMemoryRepository();
        var gen = new Base62CodeGenerator();
        var idGen = new UniqueIdGenerator();
        var service = new UrlShortenerService(repo, gen, idGen);

        string longUrl =
            "https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit";
        var shortenResult = service.CreateShortLink(longUrl, null);

        string longUrl2 =
            "https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit";
        var shortenResult2 = service.CreateShortLink(longUrl2, null);

        Assert.Equal(shortenResult, shortenResult2);
    }
}
