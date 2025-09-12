using TaskManagementSystemV2.Domain.Entitites;
using TaskManagementSystemV2.Infrastructure.DTOs;

namespace TaskManagementSystemV2.Application.Mapper;

public class TaskMapper
{
    public static void UpdateEntity(TaskItem task, TaskUpdateDTO dto)
    {
            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = (Status)dto.Status;
            task.AssignedDepartmentId = dto.AssignedDepartmentId;
            task.RejectReason = dto.RejectReason;
            task.IsDeleted = dto.IsDeleted;
    }
}