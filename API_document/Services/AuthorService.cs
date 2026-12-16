using API_document.Dtos;
using API_document.Entities;
using API_document.Repositories;

namespace API_document.Services;

public class AuthorService
{
    private readonly IAuthorRepository _repository;

    public AuthorService(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Author>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _repository.GetByIdAsync(id);
    }

    public Task<Author> AddAsync(AuthorDto author)
    {
        return _repository.AddAsync(new Author
        {
            FirstName = author.FirstName,
            LastName = author.LastName,
            BirthYear = author.BirthYear
        });
    }
}
