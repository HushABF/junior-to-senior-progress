namespace UrlShortener.Core.Generators
{
    public class RandomCodeGenerator : IShortCodeGenerator
    {
        private int _maxCodeLength = 7;

        private const string Alphabet =
            "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public string Generate()
        {
            return "";
        }
    }
}
