using IdentityService.Domain.Common;
using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace IdentityService.Infrastructure.Persistance
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // This dynamically applies UserConfiguration and any future configurations
            // located in the IdentityService.Infrastructure assembly.
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

        // Here is the magic for our Auditable Entities!
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        // Later, we will inject the HTTP Context to get the actual logged-in user
                        entry.Entity.SetCreationAudit("System_Register");
                        break;
                    case EntityState.Modified:
                        entry.Entity.SetUpdateAudit("System_Update");
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
