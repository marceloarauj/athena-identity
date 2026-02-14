using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IRoleRepository
    {
        public Task AddAsync(RoleEntity entity, CancellationToken cancellationToken);
        public Task<RoleEntity?> GetByName(string name);
        public Task SaveChangesAsync();
    }
}
