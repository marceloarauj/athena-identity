using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        public Task<List<PermissionEntity>> GetByCodesAsync(List<string> codes);
        public Task<List<PermissionEntity>> GetAllAsync();
    }
}
