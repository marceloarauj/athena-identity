using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Interfaces.Repositories;
using Mediator.Mediator;

namespace Identity.Application.Handlers
{
    public class UpdateUserPermissionHandler(IUnitOfWork unitOfWork)
        : IMessageHandler<UpdateUserPermissionCommand, AthenaApiResponse<object>>
    {
        public async Task<AthenaApiResponse<object>> Handle(UpdateUserPermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await unitOfWork.UserPermissionRepository.GetByUserAndCodeAsync(request.UserId, request.Code);

            if (permission is null)
                return AthenaApiResponse<object>.Fail("Permission not found for user");

            if (request.IsGranted)
                permission.GrantPermission();
            else
                permission.RevokePermission();

            await unitOfWork.CommitAsync();

            return AthenaApiResponse<object>.Ok(null!);
        }
    }
}
