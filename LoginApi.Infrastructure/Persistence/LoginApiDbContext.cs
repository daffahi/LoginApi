using Microsoft.EntityFrameworkCore;
using LoginApi.Domain.Entities;

namespace LoginApi.Infrastructure.Persistence
{
    public class LoginApiDbContext : DbContext
    {
        public LoginApiDbContext(DbContextOptions<LoginApiDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoginApiDbContext).Assembly);
        }
    }
}
