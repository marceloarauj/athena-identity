using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Output;
using Identity.Application.Interfaces.Repositories;
using Mediator.Mediator;

namespace Identity.Application.Handlers
{
    public class GetUserPermissionsHandler(IUnitOfWork unitOfWork)
        : IMessageHandler<GetUserPermissionsCommand, AthenaApiResponse<List<UserPermissionResponseDto>>>
    {
        public async Task<AthenaApiResponse<List<UserPermissionResponseDto>>> Handle(GetUserPermissionsCommand request, CancellationToken cancellationToken)
        {
            var permissions = await unitOfWork.UserPermissionRepository.GetAllPermissionsByUserIdAsync(request.UserId);

            var result = permissions.Select(p => new UserPermissionResponseDto
            {
                Code = p.Permission!.Code,
                Description = p.Permission.Description,
                IsGranted = p.IsGranted
            }).ToList();

            return AthenaApiResponse<List<UserPermissionResponseDto>>.Ok(result);
        }
    }
}
