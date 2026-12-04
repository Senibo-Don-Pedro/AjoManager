using Ajo.Api.Model.Dto.Request;
using Ajo.Api.Model.Dto.Response;

namespace Ajo.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}