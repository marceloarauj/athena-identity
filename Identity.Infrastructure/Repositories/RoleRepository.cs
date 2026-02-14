using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class RoleRepository(AppDbContext dbContext) : IRoleRepository
    {
        public async Task AddAsync(RoleEntity entity, CancellationToken cancellationToken)
        {
            await dbContext.Roles.AddAsync(entity, cancellationToken);
        }

        public async Task<RoleEntity?> GetByName(string name)
        {
            return await dbContext.Roles.FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task SaveChangesAsync()
        {
            await dbContext.SaveChangesAsync();
        }
    }
}
