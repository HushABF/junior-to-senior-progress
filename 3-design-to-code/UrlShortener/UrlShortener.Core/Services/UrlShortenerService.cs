using UrlShortener.Core.Exceptions;
using UrlShortener.Core.Generators;
using UrlShortener.Core.Models;
using UrlShortener.Core.Repositories;

namespace UrlShortener.Core.Services;

public class UrlShortenerService
{
    private IUrlRepository _repository;
    private IShortCodeGenerator _shortCodeGenerator;

    private IIdGenerator _idGenerator;

    public UrlShortenerService(
        IUrlRepository repository,
        IShortCodeGenerator shortCodeGenerator,
        IIdGenerator idGenerator
    )
    {
        _repository = repository;
        _shortCodeGenerator = shortCodeGenerator;
        _idGenerator = idGenerator;
    }

    public string CreateShortLink(string longUrl, DateTime? expiryDate)
    {
        var existingUrl = _repository.FetchByLongUrl(longUrl);
        if (existingUrl is not null)
            return existingUrl.ShortUrl;

        if (expiryDate < DateTime.UtcNow)
            throw new LinkExpirationTimeException(longUrl);

        var urlId = _idGenerator.NextId();

        var shortUrl = _shortCodeGenerator.Generate();

        Url newUrl = new Url(urlId, longUrl, shortUrl, expiryDate: expiryDate);

        _repository.Add(newUrl);

        return shortUrl;
    }

    public string ResolveShortUrl(string code)
    {
        Url? existingUrl = _repository.FetchByShortUrl(code);

        if (existingUrl is null)
            throw new ShortCodeNotFoundException(code);

        if (existingUrl.IsExpired())
            throw new LinkExpiredException(code);

        existingUrl.IncrementClick();

        _repository.Update(existingUrl);

        return existingUrl.LongUrl;
    }


    public void CreateAlias(string shortCode, string alias)
    {
        Url? existingUrl = _repository.FetchByShortUrl(shortCode);

        if (existingUrl is null)
            throw new ShortCodeNotFoundException(shortCode);

        Url? existingUrlWithAlias = _repository.FetchByShortUrl(alias);

        if (existingUrlWithAlias is not null)
            throw new DuplicateAliasException(alias);

        existingUrl.SetAlias(alias);
        _repository.Update(existingUrl);
    }
}
