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

    public Task<Author> AddAsync(AuthorDto dto)
    {
        return _repository.AddAsync(CreateAuthor(dto, 0));
    }

    public Task<bool> UpdateAsync(int id, AuthorDto dto)
    {
        return _repository.UpdateAsync(CreateAuthor(dto, id));
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static Author CreateAuthor(AuthorDto dto, int id)
    {
        return new Author
        {
            Id = id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            BirthYear = dto.BirthYear
        };
    }
}
