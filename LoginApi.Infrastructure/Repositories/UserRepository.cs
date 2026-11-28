using LoginApi.Application.Interfaces;
using LoginApi.Domain.Entities;
using LoginApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LoginApi.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LoginApiDbContext _context;

        public UserRepository(LoginApiDbContext context)
        {
            _context = context;
        }

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
            => _context.Users.AnyAsync(u => u.Email == email, cancellationToken);

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
            => _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
