using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<InstitutionEntity> Institutions { get; set; }
        public DbSet<InstitutionDesignEntity> InstitutionDesigns { get; set; }
        public DbSet<PermissionEntity> Permissions { get; set; }
        public DbSet<PermissionGroupEntity> PermissionGroups { get; set; }
        public DbSet<UserPermissionEntity> UserPermissions { get; set; }
        public DbSet<RolePermissionEntity> RolePermissions { get; set; }
    }
}