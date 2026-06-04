using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Domain.Entities;

namespace Identity.Infrastructure.Services
{
    public class PermissionService(IUnitOfWork unitOfWork) : IPermissionService
    {
        public async Task CreateInitialPermissions(UserEntity user)
        {
            var rolePermissions = await unitOfWork
                .RolePermissionRepository
                .FindByRoleId(user.RoleId);

            var permissions = rolePermissions.Select(rp => new UserPermissionEntity
            {
                User = user,
                Permission = rp.Permission,
                IsGranted = true
            }).ToList();

            await unitOfWork.UserPermissionRepository.AddRangeAsync(permissions);
        }

        public async Task CreateAllPermissions(UserEntity user)
        {
            var allPermissions = await unitOfWork.PermissionRepository.GetAllAsync();

            var permissions = allPermissions.Select(p => new UserPermissionEntity
            {
                User = user,
                Permission = p,
                IsGranted = true
            }).ToList();

            await unitOfWork.UserPermissionRepository.AddRangeAsync(permissions);
        }
    }
}
