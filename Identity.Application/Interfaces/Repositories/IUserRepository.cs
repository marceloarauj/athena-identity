using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task CreateAsync(UserEntity user, CancellationToken cancellationToken);
        Task<UserEntity> UpdateAsync(UserEntity user);
        Task<UserEntity?> GetByIdAsync(Guid id);
        Task<UserEntity?> GetByEmailAsync(string email);
        Task<bool> SaveChangesAsync();
    }
}