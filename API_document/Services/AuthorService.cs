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
}
