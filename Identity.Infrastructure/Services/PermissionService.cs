using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Domain.Entities;

namespace Identity.Infrastructure.Services
{
    public class PermissionService() : IPermissionService
    {
        public async Task<List<UserPermissionEntity>> CreateInitialPermissions(Guid roleId)
        {
            //var initialPermissions = rolePermissionLayoutEntityRepository.FindByRoleId(roleId);

            //var permissions = new List<UserPermissionEntity>();

            //initialPermissions.ForEach(permission =>
            //{
            //    permissions.Add(new UserPermissionEntity
            //    {
            //        UserId = roleId,
            //        PermissionId = permission.PermissionId,
            //        IsGranted = true
            //    });
            //});

            //return permissions;
            return [];
        }
    }
}
