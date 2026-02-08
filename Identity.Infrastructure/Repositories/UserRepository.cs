using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task CreateAsync(UserEntity user, CancellationToken cancellationToken)
        {
            await context.AddAsync(user, cancellationToken);
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await context.Users
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();
        }

        public async Task<UserEntity?> GetByIdAsync(Guid id)
        {
            return await context.Users
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveChangesAsync()
        {
            await context.SaveChangesAsync();
            return true;
        }

        public Task<UserEntity> UpdateAsync(UserEntity user)
        {
            throw new NotImplementedException();
        }
    }
}
