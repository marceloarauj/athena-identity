using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Output;
using Mediator.Mediator;
using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;

namespace Identity.Application.Handlers
{
    public class CreateRoleHandler
    (
        IUnitOfWork unitOfWork
    ) : IMessageHandler<CreateRoleCommand, AthenaApiResponse<CreateRoleResponseDto>>
    {
        public async Task<AthenaApiResponse<CreateRoleResponseDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var existingRole = await unitOfWork.RoleRepository.GetByName(request.Dto.Name);

            if (existingRole is not null)
                return AthenaApiResponse<CreateRoleResponseDto>.UnprocessableEntity("Role with the same name already exists.");

            var role = new RoleEntity { Name = request.Dto.Name, Description = request.Dto.Description };

            await unitOfWork.RoleRepository.AddAsync(role, cancellationToken);

            await CreatePermissions(role, request.Dto.PermissionCodes);

            var responseDto = new CreateRoleResponseDto 
            {
                Id = role.Id,
                Name = role.Name
            };

            await unitOfWork.CommitAsync();

            return AthenaApiResponse<CreateRoleResponseDto>.Created(responseDto);
        }

        private async Task CreatePermissions(RoleEntity role, List<string> codes)
        {
            var permissionList = new List<RolePermissionEntity>();
            var permissions = await unitOfWork.PermissionRepository.GetByCodesAsync(codes);

            foreach (var permission in permissions)
            {
                var rolePermission = new RolePermissionEntity { Role = role, Permission = permission };
                permissionList.Add(rolePermission);
            }

            await unitOfWork.RolePermissionRepository.AddAsync(permissionList);
        }
    }
}
