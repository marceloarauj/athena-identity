using AthenaUnionLibrary.ApiResponse;
using AutoMapper;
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
        IPermissionService permissionService,
        IMapper mapper
    ) : IRequestHandler<UserRegisterCommand, AthenaApiResponse<UserRegisterResponseDto>>
    {
        public async Task<AthenaApiResponse<UserRegisterResponseDto>> Handle(UserRegisterCommand request, CancellationToken cancellationToken)
        {
            var emailExists = await userRepository.GetByEmailAsync(request.Dto.Email);

            if(emailExists != null) return AthenaApiResponse<UserRegisterResponseDto>.UnprocessableEntity("Email already exists");

            var user = mapper.Map<UserEntity>(request.Dto);

            await permissionService.CreateInitialPermissions(Guid.NewGuid()); // ajustar o roleId

            await userRepository.CreateAsync(user, cancellationToken);

            await identityProvider.CreateUser(request.Dto);
            
            //SetUserRolePermissions(user);

            await userRepository.SaveChangesAsync();

            return AthenaApiResponse<UserRegisterResponseDto>.Created(null);
        }
    }
}
