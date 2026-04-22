using IdentityService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<bool> IsEmailUniqueAsync(string email);
        Task SaveChangesAsync();
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task UpdateAsync(User user);
    }
}
