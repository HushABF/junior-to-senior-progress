# URL Shortener — Core Domain Class Diagram

```mermaid
classDiagram
    class Url {
        +long Id
        +string LongUrl
        +string ShortUrl
        +string? Alias
        +DateTime ExpiryDate
        +int ClickCounter
        +IsExpired() bool
        +IncrementClick() void
        +SetAlias(string alias) void
    }

    class IShortCodeGenerator {
        <<interface>>
        +Generate() string
    }

    class Base62CounterGenerator {
        -long _counter
        -string _alphabet
        +Generate() string
    }

    class RandomCodeGenerator {
        -int _codeLength
        -string _alphabet
        +Generate() string
    }

    class IIdGenerator {
        <<interface>>
        +NextId() long
    }

    class UniqueIdGenerator {
        -long _currentId
        +NextId() long
    }

    class IUrlRepository {
        <<interface>>
        +Add(Url url) void
        +FetchByLongUrl(string longUrl) Url?
        +FetchByShortUrl(string code) Url?
        +Update(Url url) void
    }

    class InMemoryUrlRepository {
        -Dictionary~string, Url~ _byShortCode
        -Dictionary~string, Url~ _byLongUrl
        -Dictionary~string, Url~ _byAlias
        +Add(Url url) void
        +FetchByLongUrl(string longUrl) Url?
        +FetchByShortUrl(string code) Url?
        +Update(Url url) void
    }

    class UrlShortenerService {
        -IUrlRepository _repository
        -IShortCodeGenerator _codeGenerator
        -IIdGenerator _idGenerator
        +CreateShortLink(string longUrl, DateTime? expiryDate) string
        +ResolveShortUrl(string code) string
        +CreateAlias(string shortCode, string alias) void
    }

    note for IUrlRepository "code can be either shortUrl or alias"

    IShortCodeGenerator <|.. Base62CounterGenerator
    IShortCodeGenerator <|.. RandomCodeGenerator
    IIdGenerator <|.. UniqueIdGenerator
    IUrlRepository <|.. InMemoryUrlRepository

    UrlShortenerService o-- IShortCodeGenerator
    UrlShortenerService o-- IIdGenerator
    UrlShortenerService o-- IUrlRepository

    IUrlRepository ..> Url
    UrlShortenerService ..> Url
```

## SOLID Principles Supported by Interfaces

- **`IShortCodeGenerator` — Open/Closed Principle (OCP):** New short-code generation strategies (e.g., `Base62CounterGenerator`, `RandomCodeGenerator`) can be added and swapped at runtime without modifying `UrlShortenerService` or adding conditional checks.
- **`IUrlRepository` — Dependency Inversion Principle (DIP):** High-level `UrlShortenerService` depends on the `IUrlRepository` abstraction rather than a concrete storage class like `InMemoryUrlRepository`, allowing a database repository to be plugged in later without changing service code.
