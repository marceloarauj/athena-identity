using Identity.Application.Dto.Output;

namespace Identity.Application.Interfaces
{
    public interface IUserPermissionRepository
    {
        Task<List<UserPermissionResponseDto>> GetAllPermissions(string sub);
        bool HasPermission(string userId, string permission);
        bool GrantPermission(Guid userId, string code, bool granted);
        void RevokePermission(string userId, string permission);
    }
}