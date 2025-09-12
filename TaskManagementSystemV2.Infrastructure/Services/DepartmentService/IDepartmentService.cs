namespace TaskManagementSystemV2.Infrastructure.Services.DepartmentService;

public interface IDepartmentService
{
    Task<List<Department>> GetAllDepartmentAsync();
    Task<Department> GetDepartmentByIdAsync(Guid id);
    Task<Department> CreateDepartmentAsync(Department department);
}