using Identity.Application.Dto.Output;
using Identity.Application.Interfaces;
using MediatR;

namespace Identity.Application.Queries.UserPermission
{
    public record GetUserPermissionsQuery(string Sub) : IRequest<List<UserPermissionResponseDto>>;

    public class GetUserPermissionsHandler(IUserPermissionRepository userPermission) : IRequestHandler<GetUserPermissionsQuery, List<UserPermissionResponseDto>>
    {
        public async Task<List<UserPermissionResponseDto>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await userPermission.GetAllPermissions(request.Sub);
        }
    }
}