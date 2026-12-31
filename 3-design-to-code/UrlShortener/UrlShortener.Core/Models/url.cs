using UrlShortener.Core.Exceptions;

namespace UrlShortener.Core.Models;

public class Url
{
    public long Id
    {
        get;
        private init
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Id can't be less than zero");

            field = value;
        }
    }
    public string LongUrl
    {
        get;
        private init
        {
            if (
                !Uri.TryCreate(value, UriKind.Absolute, out var result)
                || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps)
            )
            {
                throw new InvalidUrlException(value);
            }

            field = value;
        }
    }

    public string ShortUrl
    {
        get;
        private init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("this value can't have this input");

            field = value;
        }
    }

    public string? Alias
    {
        get;
        private set
        {
            if (value is not null && string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidAliasException("this Alias can't be used");
            }
            field = value;
        }
    }

    public DateTime? ExpiryDate { get; }

    public int ClickCounter { get; private set; } = 0;

    public Url(
        long id,
        string longUrl,
        string shortUrl,
        string? alias = null,
        DateTime? expiryDate = null
    )
    {
        Id = id;
        LongUrl = longUrl;
        ShortUrl = shortUrl;
        Alias = alias;
        ExpiryDate = expiryDate;
    }

    public bool IsExpired()
    {
        return ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.UtcNow;
    }

    public void IncrementClick()
    {
        ClickCounter += 1;
    }

    public void SetAlias(string alias)
    {
        if (string.IsNullOrWhiteSpace(alias))
        {
            throw new InvalidAliasException("this alias can't be set");
        }
        Alias = alias;
    }
}
