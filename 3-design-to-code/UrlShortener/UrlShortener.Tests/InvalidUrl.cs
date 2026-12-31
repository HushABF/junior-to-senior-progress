using UrlShortener.Core.Exceptions;
using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class InvalidUrlTest
{
    [Fact]
    public void Url_Invalid_ShouldReject()
    {
        var repo = new InMemoryRepository();
        var gen = new Base62CodeGenerator();
        var idGen = new UniqueIdGenerator();
        var service = new UrlShortenerService(repo, gen, idGen);

        string invalidUrl = "not a real url";

        Assert.Throws<InvalidUrlException>(() => service.CreateShortLink(invalidUrl, null));
    }
}
