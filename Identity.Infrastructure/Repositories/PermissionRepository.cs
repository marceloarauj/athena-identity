using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class PermissionRepository(AppDbContext dbContext) : IPermissionRepository
    {
        public async Task<List<PermissionEntity>> GetByIds(List<Guid> ids)
        {
            return await dbContext.Permissions.Where(p => ids.Contains(p.Id)).ToListAsync();
        }
    }
}
