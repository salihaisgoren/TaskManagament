namespace TaskManagament.Interfaces
{
    public interface ITaskRepository
    {
        ICollection<TaskManagament.Models.Task> GetTasks();
        TaskManagament.Models.Task GetTask(int Id);
        ICollection<TaskManagament.Models.Task> GetTasksByAssignedId(int AssignedId);
        ICollection<TaskManagament.Models.Task> GetTasksByAuthorId(int AuthorId);
        ICollection<TaskManagament.Models.Task> GetTasksByProjectId(int ProjectId);
        ICollection<TaskManagament.Models.Task> GetTasksByCreatedUserId(int CreatedUserId);
        ICollection<TaskManagament.Models.Task> GetTasksByStatus(bool Status);
        bool TaskExists(int Id);
        bool CreateTask(TaskManagament.Models.Task task);
        bool UpdateTask(TaskManagament.Models.Task task);
        bool SoftDeleteTask(int Id);
        bool Save();
    }
}
