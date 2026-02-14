using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Domain.Entities;
using MediatR;
namespace Identity.Application.Handlers
{
    public class UserRegisterHandler
    (
        IUserRepository userRepository,
        IIdentityProvider identityProvider,
        IPermissionService permissionService
    ) : IRequestHandler<UserRegisterCommand, AthenaApiResponse<UserRegisterResponseDto>>
    {
        public async Task<AthenaApiResponse<UserRegisterResponseDto>> Handle(UserRegisterCommand request, CancellationToken cancellationToken)
        {
            var emailExists = await userRepository.GetByEmailAsync(request.Dto.Email);

            if(emailExists != null) return AthenaApiResponse<UserRegisterResponseDto>.UnprocessableEntity("Email already exists");

            var user = new UserEntity
            {
                Email = request.Dto.Email,
                FirstName = request.Dto.FirstName,
                LastName = request.Dto.LastName,
                Password = "Password",    
            };

            await permissionService.CreateInitialPermissions(Guid.NewGuid()); // ajustar o roleId

            await userRepository.CreateAsync(user, cancellationToken);

            await identityProvider.CreateUser(request.Dto);
            
            //SetUserRolePermissions(user);

            await userRepository.SaveChangesAsync();

            return AthenaApiResponse<UserRegisterResponseDto>.Created(null);
        }
    }
}
