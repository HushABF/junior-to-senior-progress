using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class ResolveCounterTest
{
    [Fact]
    public void UrlCounter_Resolve_ShouldIncrement()
    {
        var repo = new InMemoryRepository();
        var gen = new Base62CodeGenerator();
        var idGen = new UniqueIdGenerator();
        var service = new UrlShortenerService(repo, gen, idGen);

        string longUrl = "https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit";
        var shortenResult = service.CreateShortLink(longUrl, null);


        var resolveResult = service.ResolveShortUrl(shortenResult);

        var desiredUrl = repo.FetchByLongUrl(longUrl);
        Assert.Equal(1,desiredUrl!.ClickCounter);
    }
}
