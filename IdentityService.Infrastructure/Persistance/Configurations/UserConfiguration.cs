// IdentityService.Infrastructure/Persistance/Configurations/UserConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IdentityService.Domain.Entities;

namespace IdentityService.Infrastructure.Persistance.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Table mapping
            builder.ToTable("Users");

            // Primary Key
            builder.HasKey(u => u.Id);

            // Existing Properties
            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.HasIndex(u => u.Email)
                   .IsUnique(); // Ensure no duplicate accounts

            builder.Property(u => u.PasswordHash)
                   .IsRequired();

            // NEW: Refresh Token Properties
            // We set these as not required (nullable) because a user 
            // won't have a refresh token until they log in.
            builder.Property(u => u.RefreshToken)
                   .HasMaxLength(200) // Secure baseline for base64 generated strings
                   .IsRequired(false);

            builder.Property(u => u.RefreshTokenExpiryTime)
                   .IsRequired(false);

            // Optional: Index the refresh token if you plan on doing reverse lookups
             builder.HasIndex(u => u.RefreshToken).IsUnique(); 
        }
    }
}