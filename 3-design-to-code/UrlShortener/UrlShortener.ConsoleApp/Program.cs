using UrlShortener.Core.Generators;
using UrlShortener.Core.Repositories;
using UrlShortener.Core.Services;

var repo = new InMemoryRepository();
var gen = new Base62CodeGenerator();
var idGen = new UniqueIdGenerator();
var service = new UrlShortenerService(repo, gen, idGen);

while (true)
{
    Console.WriteLine("1. Shorten a long URL");
    Console.WriteLine("2. Resolve a short link");
    Console.WriteLine("3. Create Alias");

    Console.WriteLine("");
    Console.WriteLine("Enter a number");

    string? input = Console.ReadLine();

    try
    {
        switch (input)
        {
            case "1":
                string longUrlInput = Console.ReadLine();
                var result = service.CreateShortLink(longUrlInput, null);
                Console.WriteLine(result);
                break;

            case "2":
                string shortUrlInput = Console.ReadLine();
                var result2 = service.ResolveShortUrl(shortUrlInput);
                Console.WriteLine(result2);
                break;

            case "3":
                string shortCodeInput = Console.ReadLine();
                string aliasInput = Console.ReadLine();
                service.CreateAlias(shortCodeInput, aliasInput);
                break;
            default:
                Console.WriteLine("Wrong Choise");
                break;
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
