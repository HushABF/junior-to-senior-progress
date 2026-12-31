using UrlShortener.Core.Exceptions;
using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class UnknownCodeTest
{
    [Fact]
    public void Code_Unknown_ShouldNotFound()
    {
        var repo = new InMemoryRepository();
        var gen = new Base62CodeGenerator();
        var idGen = new UniqueIdGenerator();
        var service = new UrlShortenerService(repo, gen, idGen);

        Assert.Throws<ShortCodeNotFoundException>(() => service.ResolveShortUrl("random"));
    }
}
