using Identity.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Identity.Infrastructure.Repositories
{
    public class UnitOfWork
    (
        AppDbContext context,
        IRoleRepository roleRepository,
        IUserPermissionRepository userPermissionRepository,
        IPermissionRepository permissionRepository,
        IRolePermissionRepository rolePermissionRepository,
        IUserRepository userRepository
    ) : IUnitOfWork
    {
        private readonly AppDbContext _context = context;
        private IDbContextTransaction? _transaction;

        public IRoleRepository RoleRepository { get; } = roleRepository;
        public IUserPermissionRepository UserPermissionRepository { get; } = userPermissionRepository;
        public IPermissionRepository PermissionRepository { get; } = permissionRepository;
        public IRolePermissionRepository RolePermissionRepository { get; } = rolePermissionRepository;
        public IUserRepository UserRepository { get; } = userRepository;

        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
                return;

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();

            if (_transaction == null) return;

            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();

            _transaction = null;
        }

        public async Task RollbackAsync()
        {
            if (_transaction == null) return;

            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
