using API_document.Entities;

namespace API_document.Repositories;

public class InMemoryAuthorRepository : IAuthorRepository
{
    private readonly object _lock = new();
    private readonly List<Author> _authors =
    [
        new Author { Id = 1, FirstName = "Karel", LastName = "Čapek", BirthYear = 1890 },
        new Author { Id = 2, FirstName = "Božena", LastName = "Němcová", BirthYear = 1820 },
        new Author { Id = 3, FirstName = "Jaroslav", LastName = "Hašek", BirthYear = 1883 }
    ];

    private int _nextId;

    public InMemoryAuthorRepository()
    {
        _nextId = _authors.Max(author => author.Id) + 1;
    }

    public Task<List<Author>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_authors.ToList());
        }
    }

    public Task<Author?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_authors.Find(author => author.Id == id));
        }
    }

    public Task<Author> AddAsync(Author author)
    {
        lock (_lock)
        {
            author.Id = _nextId++;
            _authors.Add(author);
            return Task.FromResult(author);
        }
    }
}
