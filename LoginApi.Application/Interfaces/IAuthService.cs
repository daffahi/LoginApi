using LoginApi.Application.Common;
using LoginApi.Application.DTOs;

namespace LoginApi.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    }
}
