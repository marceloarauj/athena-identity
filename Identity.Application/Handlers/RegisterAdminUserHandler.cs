using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Domain.Entities;
using Mediator.Mediator;

namespace Identity.Application.Handlers
{
    public class RegisterAdminUserHandler(
        IUnitOfWork unitOfWork,
        IIdentityProvider identityProvider,
        IPermissionService permissionService
    ) : IMessageHandler<RegisterAdminUserCommand, AthenaApiResponse<UserRegisterResponseDto>>
    {
        public async Task<AthenaApiResponse<UserRegisterResponseDto>> Handle(RegisterAdminUserCommand request, CancellationToken cancellationToken)
        {
            var emailExists = await unitOfWork.UserRepository.GetByEmailAsync(request.Dto.Email);
            if (emailExists != null)
                return AthenaApiResponse<UserRegisterResponseDto>.UnprocessableEntity("Email already exists");

            var adminRole = await unitOfWork.RoleRepository.GetByName("Admin");
            if (adminRole == null)
                return AthenaApiResponse<UserRegisterResponseDto>.UnprocessableEntity("Admin role not found");

            var user = new UserEntity
            {
                Email = request.Dto.Email,
                FirstName = request.Dto.FirstName,
                LastName = request.Dto.LastName,
                Password = "WAITING_PASSWORD",
                RoleId = adminRole.Id,
                InstitutionId = request.Dto.InstitutionId
            };

            var keycloakDto = new UserRegisterDto
            {
                FirstName = request.Dto.FirstName,
                LastName = request.Dto.LastName,
                Email = request.Dto.Email,
                RoleId = adminRole.Id,
                InstitutionId = request.Dto.InstitutionId
            };

            var sub = await identityProvider.CreateUser(keycloakDto);
            user.Sub = sub;

            await unitOfWork.UserRepository.CreateAsync(user, cancellationToken);
            await permissionService.CreateAllPermissions(user);
            await unitOfWork.CommitAsync();

            return AthenaApiResponse<UserRegisterResponseDto>.Created(null);
        }
    }
}
