using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Interfaces;

namespace TaskManagament.Repository
{
    public class TaskRepository:ITaskRepository
    {
        private readonly DataContext _context;

        public TaskRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<TaskManagament.Models.Task> GetTasks()
        {
            return _context.Tasks
                .Include(t => t.Assigned)
                .Include(t => t.Author)
                .Include(t => t.Project)
                .Include(t => t.CreatedUser)
                .Where(tw => tw.Status == true)
                .OrderBy(t => t.Id)
                .ToList();
        }

        public TaskManagament.Models.Task GetTask(int Id)
        {
            return _context.Tasks
                .Include(t => t.Assigned)
                .Include(t => t.Author)
                .Include(t => t.Project)
                .Include(t => t.CreatedUser)
                .FirstOrDefault(t => t.Id == Id);
        }

        public ICollection<TaskManagament.Models.Task> GetTasksByAssignedId(int AssignedId)
        {
            return _context.Tasks
                .Where(t => t.AssignedId == AssignedId)
                .ToList();
        }

        public ICollection<TaskManagament.Models.Task> GetTasksByAuthorId(int AuthorId)
        {
            return _context.Tasks
                .Where(t => t.AuthorId == AuthorId)
                .ToList();
        }

        public ICollection<TaskManagament.Models.Task> GetTasksByProjectId(int ProjectId)
        {
            return _context.Tasks
                .Where(t => t.ProjectId == ProjectId)
                .ToList();
        }

        public ICollection<TaskManagament.Models.Task> GetTasksByCreatedUserId(int CreatedUserId)
        {
            return _context.Tasks
                .Where(t => t.CreatedUserId == CreatedUserId)
                .ToList();
        }

        public ICollection<TaskManagament.Models.Task> GetTasksByStatus(bool Status)
        {
            return _context.Tasks
                .Where(t => t.Status == Status)
                .ToList();
        }

        public bool TaskExists(int Id)
        {
            return _context.Tasks.Any(t => t.Id == Id);
        }

        public bool CreateTask(TaskManagament.Models.Task task)
        {
            _context.Tasks.Add(task);
            return Save();
        }

        public bool UpdateTask(TaskManagament.Models.Task task)
        {
            _context.Tasks.Update(task);
            return Save();
        }

        public bool SoftDeleteTask(int Id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == Id);
            if (task == null) return false;

            task.Status = false;
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }


    }
}
