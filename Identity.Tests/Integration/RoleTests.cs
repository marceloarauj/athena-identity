using Identity.Application.Commands;
using Identity.Application.Dto.Input;
using Identity.Application.Handlers;
using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Moq;


namespace Identity.Tests.Integration
{
    public class RoleTests
    {
        [Fact]
        public async Task CreateRole_ShouldReturnCreatedRole()
        {
            // Arrange
            var uow = new Mock<IUnitOfWork>();

            var roleRepoMock = new Mock<IRoleRepository>();
            roleRepoMock.Setup(r => r.GetByName("Admin")).ReturnsAsync((RoleEntity?)null);
            uow.Setup(u => u.RoleRepository).Returns(roleRepoMock.Object);

            var permissions = new List<PermissionEntity>
            {
                new() { Code = "Permission1", Description = "Permission1" },
                new() { Code = "Permission2", Description = "Permission2" }
            };
            var permissionRepoMock = new Mock<IPermissionRepository>();
            permissionRepoMock.Setup(r => r.GetByCodesAsync(It.IsAny<List<string>>())).ReturnsAsync(permissions);
            uow.Setup(u => u.PermissionRepository).Returns(permissionRepoMock.Object);

            var rolePermissionRepoMock = new Mock<IRolePermissionRepository>();
            uow.Setup(u => u.RolePermissionRepository).Returns(rolePermissionRepoMock.Object);

            var roleEntity = new RoleEntity { Name = "Admin", Description = "User Admin" };

            var createRoleDto = new CreateRoleDto
            {
                Name = roleEntity.Name,
                Description = roleEntity.Description,
                PermissionCodes = ["Permission1", "Permission2"]
            };

            var handler = new CreateRoleHandler(uow.Object);

            var command = new CreateRoleCommand(createRoleDto);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(createRoleDto.Name, result.Data.Name);

            uow.Verify(r => r.PermissionRepository,Times.Once);

            //uow.Verify(r =>
            //    r.AddAsync(It.Is<RoleEntity>(x => x.Name == roleEntity.Name && x.Description == roleEntity.Description),
            //               It.IsAny<CancellationToken>()),
            //    Times.Once);
        }
    }
}
