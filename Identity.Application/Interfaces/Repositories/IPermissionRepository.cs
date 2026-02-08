using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        public Task<List<PermissionEntity>> GetByIds(List<Guid> ids);
    }
}
