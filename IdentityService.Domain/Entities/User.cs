using IdentityService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Domain.Entities
{
    public class User : BaseAuditableEntity
    {
        public Guid Id { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }

        // We will store the hashed password
        public string PasswordHash { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsActive { get; private set; }

        // New Refresh Token Properties
        public string? RefreshToken { get; private set; }
        public DateTime? RefreshTokenExpiryTime { get; private set; }

        // Parameterless constructor required by Entity Framework Core
        private User() { }

        // Factory method to control how a User is initially created
        public static User Create(string firstName, string lastName, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PasswordHash = passwordHash,
                IsActive = true
            };

            // Temporarily set creation audit here. 
            // In a fully mature system, EF Core will handle this automatically!
            user.SetCreationAudit("System");

            return user;
        }

        // Domain Behaviors - encapsulating business rules
        public void DeactivateAccount()
        {
            IsActive = false;
        }

        public void UpdateProfile(string firstName, string lastName, string updatedBy)
        {
            FirstName = firstName;
            LastName = lastName;
            SetUpdateAudit(updatedBy);
        }
        public void UpdateRefreshToken(string token, DateTime expiryTime)
        {
            RefreshToken = token;
            RefreshTokenExpiryTime = expiryTime;
        }

        public void RevokeRefreshToken()
        {
            RefreshToken = null;
            RefreshTokenExpiryTime = null;
        }
    }
}
