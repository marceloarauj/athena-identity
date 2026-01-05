using Identity.Application.Interfaces;
using MediatR;

namespace Identity.Application.Queries.UserPermission
{
    public record GrantUserPermissionQuery(Guid UserId, string Code, bool Grant) : IRequest<bool>;

    public class GrantUserPermissionHandler(IUserPermissionRepository userPermission) : IRequestHandler<GrantUserPermissionQuery, bool>
    {
        public async Task<bool> Handle(GrantUserPermissionQuery request, CancellationToken cancellationToken)
        {
            var granted = userPermission.GrantPermission(request.UserId, request.Code, request.Grant);
            return granted;
        }
    }
}
