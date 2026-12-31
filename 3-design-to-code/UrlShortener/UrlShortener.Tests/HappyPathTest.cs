using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class HappyPathTest
{
    [Fact]
    public void Link_Shorten_ShouldHappyPath()
    {
        var repo = new InMemoryRepository();
        var gen = new Base62CodeGenerator();
        var idGen = new UniqueIdGenerator();
        var service = new UrlShortenerService(repo, gen, idGen);

        string longUrl = "https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit";
        var shortenResult = service.CreateShortLink(longUrl, null);


        var resolveResult = service.ResolveShortUrl(shortenResult);


        Assert.Equal(longUrl,resolveResult);
    }
}
