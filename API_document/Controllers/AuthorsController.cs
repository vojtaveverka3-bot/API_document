using API_document.Dtos;
using API_document.Entities;
using API_document.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_document.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly AuthorService _authorService;

    public AuthorsController(AuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Author>>> GetAll()
    {
        var authors = await _authorService.GetAllAsync();
        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Author>> GetById(int id)
    {
        var author = await _authorService.GetByIdAsync(id);

        if (author is null)
        {
            return NotFound();
        }

        return Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<Author>> Create(AuthorDto dto)
    {
        var author = await _authorService.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
    }
}
