namespace UrlShortener.Core.Generators
{
    public class UniqueIdGenerator : IIdGenerator
    {
        private long _id = 1;

        public long NextId()
        {
            return _id++;
        }
    }
}
