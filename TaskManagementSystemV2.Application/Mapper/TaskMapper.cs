using TaskManagementSystemV2.Domain.Entitites;
using TaskManagementSystemV2.Infrastructure.DTOs;

namespace TaskManagementSystemV2.Application.Mapper;

public class TaskMapper
{
    public static void UpdateEntity(TaskItem task, TaskUpdateDTO dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Title))
            task.Title = dto.Title;
        if (!string.IsNullOrWhiteSpace(dto.Description))
            task.Description = dto.Description;
        if (Enum.IsDefined(typeof(Status), dto.Status))
            task.Status = (Status)dto.Status;
        if (dto.AssignedDepartmentId != Guid.Empty)
            task.AssignedDepartmentId = dto.AssignedDepartmentId;
        if (!string.IsNullOrWhiteSpace(dto.RejectReason))
            task.RejectReason = dto.RejectReason;
    }
}