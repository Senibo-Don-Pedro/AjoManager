using System.ComponentModel.DataAnnotations;

namespace Ajo.Api.Model.Dto.Request;

public record RegisterRequest
{
    [Required, EmailAddress, MaxLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(8), MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}