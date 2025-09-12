using TaskManagementSystemV2.Infrastructure.DataBase;

namespace TaskManagementSystemV2.Infrastructure.Services.DepartmentService;

public class DepartmentService(ApplicationDbContext db) : IDepartmentService
{
    private readonly ApplicationDbContext _db = db;
    
    public Task<Department> CreateDepartmentAsync(Department department)
    {
        throw new NotImplementedException();
    }

    public Task<List<Department>> GetAllDepartmentAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Department> GetDepartmentByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}