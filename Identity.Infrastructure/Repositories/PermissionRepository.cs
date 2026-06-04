using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class PermissionRepository(AppDbContext dbContext) : IPermissionRepository
    {
        public async Task<List<PermissionEntity>> GetByCodesAsync(List<string> codes)
        {
            return await dbContext.Permissions.Where(p => codes.Contains(p.Code)).ToListAsync();
        }

        public async Task<List<PermissionEntity>> GetAllAsync()
        {
            return await dbContext.Permissions.ToListAsync();
        }
    }
}
