using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Repository
{
    public class ProjectRepository:IProjectRepository
    {
        private readonly DataContext _context;
        public ProjectRepository(DataContext context)
        {
            _context = context;
        }

        public bool CreateProject(Project project)
        {
            _context.Projects.Add(project);
            return Save();
        }

        public bool SoftDeleteProject(int Id)
        {
            var project = _context.Projects.FirstOrDefault(p => p.Id == Id);
            if (project == null) return false;

            project.Status = false; 
            return Save();
        }

        public Project GetProject(int Id)
        {
            return _context.Projects
            .Include(p => p.CreatedUser)
           .Include(p => p.Tasks).FirstOrDefault(p => p.Id == Id);
        }

        public Project GetProjectByCode(string Code)
        {
            return _context.Projects.FirstOrDefault(p => p.Code == Code);
        }

        public Project GetProjectByName(string Name)
        {
            return _context.Projects.FirstOrDefault(p => p.Name == Name);
        }

       public ICollection<Project> GetProjects()
        {
            return _context.Projects
                .Where(tw => tw.Status == true)
                .Include(p => p.CreatedUser)
                .Include(p => p.Tasks)
                .OrderBy(p => p.Id)
                .ToList();
        } 

       public ICollection<Project> GetProjectsByCreatedUserId(int CreatedUserId)
        {
            return _context.Projects.Where(p => p.CreatedUserId == CreatedUserId).ToList();
        }

        public ICollection<Project> GetProjectsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.Projects.Where(p => p.CreatedDateTime >= startDate && p.CreatedDateTime <= endDate).ToList(); 
        } 

        public ICollection<Project> GetProjectsByStatus(bool Status)
        {
            return _context.Projects.Where(p => p.Status == Status).ToList();
        }

        public ICollection<Models.Task> GetTasksByProjectId(int ProjectId)
        {
            return _context.Tasks.Where(t => t.ProjectId == ProjectId).ToList(); 
        }

        public bool ProjectExists(int Id)
        {
            return _context.Projects.Any(p => p.Id == Id);
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }

        public bool UpdateProject(Project project)
        {
            _context.Projects.Update(project);
            return Save();
        }
    }
}
