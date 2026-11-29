using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Repositories;

public interface IUserRepository
{
    Task AddAsync(User user);
    void UpdateProfile(User user);
    Task UpdatePassword(Guid userId, string passwordHash);
    Task<bool> ExistActiveUserWithId(Guid userId);
    Task<bool> ExistActiveUserWithEmail(string email);
    Task<User?> GetByEmail(string email);
}
