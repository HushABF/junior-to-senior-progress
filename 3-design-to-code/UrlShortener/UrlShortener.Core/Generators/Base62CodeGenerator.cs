using System.Globalization;

namespace UrlShortener.Core.Generators
{
    public class Base62CodeGenerator : IShortCodeGenerator
    {
        private const string Alphabet =
            "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private long _counter = 100_000;

        public string Generate()
        {
            var numberBase10 = _counter;
            string resultBase62 = "";
            while (numberBase10 > 0)
            {
                resultBase62 += Alphabet[(int)(numberBase10 % 62)];
                numberBase10 /= Alphabet.Length;
            }

            ++_counter;

            var chars = resultBase62.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}
