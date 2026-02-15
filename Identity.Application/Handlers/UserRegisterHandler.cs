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
        IUnitOfWork unitOfWork,
        IIdentityProvider identityProvider,
        IPermissionService permissionService
    ) : IRequestHandler<UserRegisterCommand, AthenaApiResponse<UserRegisterResponseDto>>
    {
        public async Task<AthenaApiResponse<UserRegisterResponseDto>> Handle(UserRegisterCommand request, CancellationToken cancellationToken)
        {
            var emailExists = await unitOfWork.UserRepository.GetByEmailAsync(request.Dto.Email);

            if(emailExists != null) return AthenaApiResponse<UserRegisterResponseDto>.UnprocessableEntity("Email already exists");

            var user = new UserEntity
            {
                Email = request.Dto.Email,
                FirstName = request.Dto.FirstName,
                LastName = request.Dto.LastName,
                Password = "WAITING_PASSWORD",
                RoleId = request.Dto.RoleId    
            };

            await permissionService.CreateInitialPermissions(user);

            await unitOfWork.UserRepository.CreateAsync(user, cancellationToken);

            await identityProvider.CreateUser(request.Dto);
            
            await unitOfWork.CommitAsync();

            return AthenaApiResponse<UserRegisterResponseDto>.Created(null);
        }
    }
}
