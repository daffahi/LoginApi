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
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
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

            if (password.Length < 6)
            {
                return Result<RegisterResponse>.Failure("Password must be at least 6 characters long.", ErrorType.Validation);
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

            return Result<RegisterResponse>.Success(new RegisterResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email
            });
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
            var password = request.Password ?? string.Empty;

            if (email.Length == 0 || password.Length == 0)
            {
                return Result<LoginResponse>.Failure("Email and password are required.", ErrorType.Validation);
            }

            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

            if (password.Length < 6)
            {
                return Result<LoginResponse>.Failure("Password must be at least 6 characters long.", ErrorType.Validation);
            }

            if (user is null || !_passwordHasher.verify(password, user.PasswordHash))
            {
                return Result<LoginResponse>.Failure("Invalid email or password.", ErrorType.Unauthorized);
            }

            var token = _jwtTokenGenerator.GenerateToken(user);

            return Result<LoginResponse>.Success(new LoginResponse
            {
                Token = token,
                FullName = user.FullName,
                Email = user.Email
            });
        }
    }
}
