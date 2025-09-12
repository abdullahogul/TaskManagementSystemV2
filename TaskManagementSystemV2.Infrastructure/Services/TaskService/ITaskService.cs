namespace TaskManagementSystemV2.Infrastructure.Services.TaskService;

public interface ITaskService
{
    Task<TaskItem> GetTaskByIdAsync(Guid id);
    Task<List<TaskItem>> GetAllTasksAsync();
    Task<List<TaskItem>> GetTaskCreatedByMeAsync(Guid id);
    Task<List<TaskItem>> GetTaskAssignedToMyDepartmentAsync(Guid id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task<bool> DeleteTaskAsync(TaskItem task);
    Task<TaskItem> UpdateTaskAsync(TaskItem task);
}