using AutoMapper;
using Identity.Application.Dto.Output;
using Identity.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class UserPermissionRepository(AppDbContext dbContext, IMapper mapper) : IUserPermissionRepository
    {
        public async Task<List<UserPermissionResponseDto>> GetAllPermissions(string sub)
        {
            var users = await dbContext.Users
                .Where(u => u.Sub == sub)
                .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
                .FirstOrDefaultAsync() ?? throw new Exception("User not found");

            return mapper.Map<List<UserPermissionResponseDto>>(users.UserPermissions);
        }

        public bool GrantPermission(Guid userId, string code, bool granted)
        {
            var permission = dbContext.Permissions.Where(p => p.Code == code).FirstOrDefault() ?? throw new Exception("Permission not found");

            if (permission == null) return false;

            var userPermission = dbContext.UserPermissions
                .Where(up => up.UserId == userId && up.PermissionId == permission.Id)
                .FirstOrDefault();

            if (userPermission == null) return false; //TODO: Decide if we want to create a new UserPermission entry here

            userPermission.IsGranted = granted;

            dbContext.SaveChanges();

            return true;
        }

        public bool HasPermission(string userId, string permission)
        {
            throw new NotImplementedException();
        }

        public void RevokePermission(string userId, string permission)
        {
            throw new NotImplementedException();
        }
    }
}