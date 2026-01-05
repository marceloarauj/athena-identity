using AthenaUnionLibrary.ApiResponse;
using MediatR;

namespace Identity.Application.Applications
{
    public class PermissionApplication(IMediator mediator)
    {
        public async Task<AthenaApiResponse<object>> GetAll()
        {
            return null;
        }

        public async Task GetPermissionsByUserId(string userId)
        {
            await Task.CompletedTask;
        }

        public async Task GrantRolePermissions(Guid userId)
        {

        }
    }
}