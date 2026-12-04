namespace Ajo.Api.Model.Dto.Response;

public record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    Guid UserId,
    string Email);