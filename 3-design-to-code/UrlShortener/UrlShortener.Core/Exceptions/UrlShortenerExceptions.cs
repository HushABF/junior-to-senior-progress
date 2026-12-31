namespace UrlShortener.Core.Exceptions;

public abstract class UrlShortenerException : Exception
{
    public UrlShortenerException(string message)
        : base(message) { }
}

public class InvalidUrlException : UrlShortenerException
{
    public InvalidUrlException(string url)
        : base($"'{url}' is not a valid absolute HTTP/HTTPS URL.") { }
}

public class InvalidAliasException(string message) : UrlShortenerException(message);

public class DuplicateAliasException(string alias)
    : UrlShortenerException($"The alias '{alias}' is already in use.");

public class LinkExpiredException(string code)
    : UrlShortenerException($"The link '{code}' has expired.");

public class LinkExpirationTimeException(string code)
    : UrlShortenerException($"The link '{code}' has wrong time expiration from the past");

public class ShortCodeNotFoundException(string code)
    : UrlShortenerException($"No link found for '{code}'.");
