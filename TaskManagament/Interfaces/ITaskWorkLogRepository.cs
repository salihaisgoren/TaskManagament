using TaskManagament.Dto;
using TaskManagament.Models;

namespace TaskManagament.Interfaces
{
    public interface ITaskWorkLogRepository
    {
        ICollection<TaskWorkLog> GetTaskWorkLogs();
        TaskWorkLog GetTaskWorkLog(int Id);
        //   ICollection<TaskWorkLog> GetTaskWorkLogsByTaskId(int TaskId);
        List<TaskWorkLogDto> GetTaskWorkLogsByTaskIdWithJoin(int TaskId);
        ICollection<TaskWorkLog> GetTaskWorkLogsByUserId(int UserId);
        ICollection<TaskWorkLog> GetTaskWorkLogsByDateRange(DateTime startDate, DateTime endDate);
        ICollection<TaskWorkLog> GetTaskWorkLogsByStatus(bool Status);
        bool TaskWorkLogExists(int Id);
        bool CreateTaskWorkLog(TaskWorkLog taskWorkLog);
        bool UpdateTaskWorkLog(TaskWorkLog taskWorkLog);
        bool SoftDeleteTaskWorkLog(int Id);
        bool Save();
    }
}
