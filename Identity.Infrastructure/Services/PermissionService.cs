using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Domain.Entities;

namespace Identity.Infrastructure.Services
{
    public class PermissionService(IUnitOfWork unitOfWork) : IPermissionService
    {
        public async Task<List<UserPermissionEntity>> CreateInitialPermissions(UserEntity user)
        {
            var initialPermissions = await unitOfWork
                .RolePermissionRepository
                .FindByRoleId(user.RoleId);

            var permissions = new List<UserPermissionEntity>();

            initialPermissions.ForEach(permission =>
            {
               permissions.Add(new UserPermissionEntity
               {
                   User = user,
                   Permission = permission.Permission,
                   IsGranted = true
               });
            });

            return permissions;
        }
    }
}
