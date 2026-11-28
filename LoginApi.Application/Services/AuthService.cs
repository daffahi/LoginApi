using System.Net.Mail;
using LoginApi.Application.Common;
using LoginApi.Application.DTOs;
using LoginApi.Application.Interfaces;
using LoginApi.Domain.Entities;

namespace LoginApi.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
        {
            var fullName = (request.FullName ?? string.Empty).Trim();
            var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
            var password = request.Password ?? string.Empty;

            if (fullName.Length == 0 || fullName == string.Empty)
            {
                return Result<RegisterResponse>.Failure("Full name is required.", ErrorType.Validation);
            }

            if (email.Length == 0 || email.Length > 256 || !MailAddress.TryCreate(email, out _))
            {
                return Result<RegisterResponse>.Failure("Invalid email address.", ErrorType.Validation);
            }

            if (password.Length < 5)
            {
                return Result<RegisterResponse>.Failure("Password must be at least 5 characters long.", ErrorType.Validation);
            }

            if (await _userRepository.EmailExistsAsync(email, cancellationToken))
            {
                return Result<RegisterResponse>.Failure("Email already exists.", ErrorType.Conflict);
            }

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = _passwordHasher.Hash(password),
                CreatedBy = "System"
            };

            await _userRepository.AddAsync(user, cancellationToken);

            return Result<RegisterResponse>.Success(new RegisterResponse(user.Id, user.FullName, user.Email));
        }
    }
}
