using System.ComponentModel.DataAnnotations;

namespace API_document.Dtos;

public class AuthorDto
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    public int? BirthYear { get; set; }
}
