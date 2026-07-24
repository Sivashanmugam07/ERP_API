using Microsoft.EntityFrameworkCore;
using ERP.API.Models;

namespace ERP.API.Data
{
    public class ERPDbContext : DbContext
    {
        public ERPDbContext(DbContextOptions<ERPDbContext> options)
            : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<AspNetRole> AspNetRoles { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<ApplicationRoleGroup> ApplicationRoleGroups { get; set; }
        public DbSet<ApplicationUserGroup> ApplicationUserGroups { get; set; }

        public DbSet<StateMaster> StateMasters { get; set; }
        public DbSet<LocationMaster> LocationMasters { get; set; }

        public DbSet<CustomerMaster> CustomerMasters { get; set; }

        public DbSet<CompanyMaster> CompanyMasters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ApplicationRoleGroups has a composite key (RoleId + GroupId)
            modelBuilder.Entity<ApplicationRoleGroup>()
                .HasKey(rg => new { rg.RoleId, rg.GroupId });

            // ApplicationUserGroups has a composite key (UserId + GroupId)
            modelBuilder.Entity<ApplicationUserGroup>()
                .HasKey(ug => new { ug.UserId, ug.GroupId });
        }
    }
}