using UrlShortener.Core.Models;

namespace UrlShortener.Core.Repositories
{
    public interface IUrlRepository
    {
        public void Add(Url url);
        public Url? FetchByLongUrl(string longUrl);
        public Url? FetchByShortUrl(string code);

        public void Update(Url url);
    }
}
