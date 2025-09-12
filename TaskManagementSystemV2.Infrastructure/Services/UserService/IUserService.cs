namespace TaskManagementSystemV2.Infrastructure.Services.UserService;

public interface IUserService
{
    Task<User> Login(User user);
    Task<User> GetUserByIdAsync(Guid id);
    Task<List<User>> GetAllUsersAsync();
    Task<User> CreateUserAsync(User user);
    Task<User> UpdateUserAsync(User user);
    Task<bool> DeleteUserAsync(User user);
}