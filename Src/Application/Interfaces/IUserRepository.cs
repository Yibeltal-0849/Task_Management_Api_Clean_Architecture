using Task_Management.Domain.Entities;

namespace Task_Management.Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddUserAsync(User user);
        Task<User?> ValidateUserLoginAsync(string email, string passwordHash);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task <string>UpdateUserAsync(int userId, User user);
        Task<string> DeleteUserAsync(int userId);
         Task<User?> GetUserByEmailForLoginAsync(string email);
    }
}
