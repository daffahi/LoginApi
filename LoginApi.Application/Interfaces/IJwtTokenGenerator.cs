using LoginApi.Domain.Entities;

namespace LoginApi.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
