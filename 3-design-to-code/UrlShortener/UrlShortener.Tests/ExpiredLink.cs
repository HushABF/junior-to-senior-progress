using UrlShortener.Core.Exceptions;
using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class ExpiredLinkTest
{
    [Fact]
    public async Task Link_Expired_ShouldNotResolveAsync ()
    {
        var repo = new InMemoryRepository();
        var gen = new Base62CodeGenerator();
        var idGen = new UniqueIdGenerator();
        var service = new UrlShortenerService(repo, gen, idGen);

        string longUrl =
            "https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit";
        var shortenResult = service.CreateShortLink(
            longUrl,
            DateTime.UtcNow + new TimeSpan(0, 0, 1)
        );

        await Task.Delay(1100);

         Assert.Throws<LinkExpiredException>(() => service.ResolveShortUrl(shortenResult));
    }
}
