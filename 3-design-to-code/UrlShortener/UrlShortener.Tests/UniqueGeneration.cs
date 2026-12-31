using UrlShortener.Core.Exceptions;
using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

namespace UrlShortener.Tests;

public class UniqueGeneration
{
    [Fact]
    public void CodeGenerator_Unique_ShouldTrue()
    {
        var gen = new Base62CodeGenerator();

        HashSet<string> codes = [];
        const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        bool IsAllValidUniqueCodes()
        {
            for (int i = 1; i <= 10000; i++)
            {
                string code = gen.Generate();
                if (string.IsNullOrEmpty(code))
                    return false;

                foreach (char letter in code)
                {
                    if (!Alphabet.Contains(letter))
                        return false;
                }

                if (!codes.Add(code))
                    return false;
            }
            return true;
        }

        Assert.True(IsAllValidUniqueCodes());
    }
}
