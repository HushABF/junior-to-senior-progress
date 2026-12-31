using UrlShortener.Core.Exceptions;
using UrlShortener.Core.Models;

namespace UrlShortener.Core.Repositories
{
    public class InMemoryRepository : IUrlRepository
    {
        private Dictionary<string, Url> _byShortCode = [];
        private Dictionary<string, Url> _byLongUrl = [];
        private Dictionary<string, Url> _byAlias = [];

        public void Add(Url url)
        {
            _byShortCode.Add(url.ShortUrl, url);
            _byLongUrl.Add(url.LongUrl, url);
            if (url.Alias is not null)
                _byAlias.Add(url.Alias, url);
        }

        public Url? FetchByLongUrl(string longUrl)
        {
            var result = _byLongUrl.TryGetValue(longUrl, out var url);
            return result ? url : null;
        }

        public Url? FetchByShortUrl(string code)
        {
            var resultFromShort = _byShortCode.TryGetValue(code, out var urlFromShort);

            if (resultFromShort)
                return urlFromShort;

            var resultFromAlias = _byAlias.TryGetValue(code, out var urlFromAlias);
            if (resultFromAlias)
                return urlFromAlias;

            return null;
        }

        public void Update(Url url)
        {
            if (!_byShortCode.ContainsKey(url.ShortUrl))
                throw new ShortCodeNotFoundException(url.ShortUrl);

            _byShortCode[url.ShortUrl] = url;
            _byLongUrl[url.LongUrl] = url;

            string? oldAlias = null;
            foreach (var entry in _byAlias)
            {
                if (entry.Value.Id == url.Id && entry.Key != url.Alias)
                {
                    oldAlias = entry.Key;
                    break;
                }
            }
            if (oldAlias is not null)
                _byAlias.Remove(oldAlias);

            if (url.Alias is not null)
                _byAlias[url.Alias] = url;
        }
    }
}
