using TaskManagament.Models;

namespace TaskManagament.Interfaces
{
    public interface IProjectRepository
    {
        ICollection<Project> GetProjects();
        Project GetProject(int Id);
        Project GetProjectByName(string Name);
        Project GetProjectByCode(string Code);
        ICollection<Project> GetProjectsByStatus(bool Status);
        ICollection<Project> GetProjectsByDateRange(DateTime startDate, DateTime endDate);
        ICollection<Project> GetProjectsByCreatedUserId(int CreatedUserId);

       ICollection<TaskManagament.Models.Task> GetTasksByProjectId(int ProjectId);
        bool ProjectExists(int Id);
        bool CreateProject(Project project);
        bool UpdateProject(Project project);
        bool SoftDeleteProject(int Id);
        bool Save();

    }
}
