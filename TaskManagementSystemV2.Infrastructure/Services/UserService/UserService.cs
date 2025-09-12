using TaskManagementSystemV2.Infrastructure.DataBase;

namespace TaskManagementSystemV2.Infrastructure.Services.UserService;

public class UserService(ApplicationDbContext db) : IUserService
{
    private readonly ApplicationDbContext _db = db;
    
    public Task<User> CreateUserAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteUserAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<User> GetUserByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<User> Login(User user)
    {
        throw new NotImplementedException();
    }

    public Task<User> UpdateUserAsync(User user)
    {
        throw new NotImplementedException();
    }
}