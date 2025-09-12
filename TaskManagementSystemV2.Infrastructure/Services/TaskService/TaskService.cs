using TaskManagementSystemV2.Infrastructure.DataBase;

namespace TaskManagementSystemV2.Infrastructure.Services.TaskService;

public class TaskService(ApplicationDbContext db) : ITaskService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        await _db.Tasks.AddAsync(task);
        await _db.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteTaskAsync(TaskItem task)
    {
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return true;
    }

    //     public async Task<TaskItem> UpdateTaskAsync(TaskItem task)
    // {
    //     await 
    // }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        return await _db.Tasks.ToListAsync();
    }

    public async Task<List<TaskItem>> GetTaskAssignedToMyDepartmentAsync(Guid id)
    {
        return await _db.Tasks.Where(t => t.AssignedDepartmentId == id).ToListAsync();
    }

    public async Task<List<TaskItem>> GetTaskCreatedByMeAsync(Guid id)
    {
        return await _db.Tasks.Where(t => t.CreatedByUserId == id).ToListAsync();
    }

    public async Task<TaskItem> GetTaskByIdAsync(Guid id)
    {
       return await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public Task<TaskItem> UpdateTaskAsync(TaskItem task)
    {
        throw new NotImplementedException();
    }
}   