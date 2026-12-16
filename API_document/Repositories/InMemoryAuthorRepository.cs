using API_document.Entities;

namespace API_document.Repositories;

public class InMemoryAuthorRepository : IAuthorRepository
{
    private readonly List<Author> _authors =
    [
        new Author { Id = 1, FirstName = "Karel", LastName = "Čapek", BirthYear = 1890 },
        new Author { Id = 2, FirstName = "Božena", LastName = "Němcová", BirthYear = 1820 },
        new Author { Id = 3, FirstName = "Jaroslav", LastName = "Hašek", BirthYear = 1883 }
    ];

    public Task<List<Author>> GetAllAsync()
    {
        return Task.FromResult(_authors);
    }

    public Task<Author?> GetByIdAsync(int id)
    {
        return Task.FromResult(_authors.Find(author => author.Id == id));
    }
}
