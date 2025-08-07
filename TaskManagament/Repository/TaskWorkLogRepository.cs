using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TaskManagament.Data;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Repository
{
    public class TaskWorkLogRepository : ITaskWorkLogRepository
    {
        private readonly DataContext _context;

        public TaskWorkLogRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<TaskWorkLog> GetTaskWorkLogs()
        {
            return _context.TaskWorkLogs
                .Where(tw => tw.Status == true)
                .Include(tw => tw.Task)
                .ThenInclude(t => t.Project)
                .Include(tw => tw.User)
                .Include(tw => tw.CreatedUser)
                .OrderBy(tw => tw.Id)
                .ToList();
        }

        public TaskWorkLog GetTaskWorkLog(int Id)
        {
            return _context.TaskWorkLogs
                .Include(tw => tw.Task)
                .Include(tw => tw.User)
                .Include(tw => tw.CreatedUser)
                .FirstOrDefault(tw => tw.Id == Id);
        }

   /*     public ICollection<TaskWorkLog> GetTaskWorkLogsByTaskId(int TaskId)
        {
            return _context.TaskWorkLogs
                .Include(tw => tw.User)
                .Include(tw => tw.CreatedUser)
                .Include(tw => tw.Task)
                .ThenInclude(t=> t.Project)
                .Where(tw => tw.TaskId == TaskId && tw.Status)
                .ToList();
        }*/

        public List<TaskWorkLogDto> GetTaskWorkLogsByTaskIdWithJoin(int TaskId)
        {
            var result = (from tw in _context.TaskWorkLogs // sorgunun ana tablosu(iş kayıtlarının tutulduğu tablo)
            join user in _context.Users on tw.UserId equals user.Id // taskworklog userıd ile users tablosundaki ıd eşleştir. (iş kaydını yapan kullanıcının adı) userıd foreignkey, Users tablosunun Id alanına bağlı.
            join createdUser in _context.Users on tw.CreatedUserId equals createdUser.Id // bu kayıtları olusturan kullanıcının adı.
            join task in _context.Tasks on tw.TaskId equals task.Id// görev adı
            join project in _context.Projects on task.ProjectId equals project.Id // göreve bağlı olan proje adı
            where tw.TaskId == TaskId && tw.Status // belirli taskıd'ye sahip iş kayıtları ve silinmemiş iş kayıtları
            select new TaskWorkLogDto
            {
              Id = tw.Id,
              Name = tw.Name,
              Description = tw.Description,
              WorkTime = tw.WorkTime,
              WorkDate = tw.WorkDate,
              CreatedDateTime = tw.CreatedDateTime,
              Status = tw.Status,
              CreatedUserId = tw.CreatedUserId,
              UserId = tw.UserId,
              TaskId = tw.TaskId, 
              UserName = user.Name,
              CreatedUserName = createdUser.Name,
              TaskName = task.Name,
              ProjectName = project.Name
             }).ToList();

            return result;
        }

        public ICollection<TaskWorkLog> GetTaskWorkLogsByUserId(int UserId)
        {
            return _context.TaskWorkLogs
                .Where(tw => tw.UserId == UserId)
                .ToList();
        }

        public ICollection<TaskWorkLog> GetTaskWorkLogsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.TaskWorkLogs
                .Where(tw => tw.WorkDate >= startDate && tw.WorkDate <= endDate)
                .ToList();
        }

        public ICollection<TaskWorkLog> GetTaskWorkLogsByStatus(bool Status)
        {
            return _context.TaskWorkLogs
                .Where(tw => tw.Status == Status)
                .ToList();
        }

        public bool TaskWorkLogExists(int Id)
        {
            return _context.TaskWorkLogs.Any(tw => tw.Id == Id);
        }

        public bool CreateTaskWorkLog(TaskWorkLog taskWorkLog)
        {
            _context.TaskWorkLogs.Add(taskWorkLog);
            return Save();
        }

        public bool UpdateTaskWorkLog(TaskWorkLog taskWorkLog)
        {
            _context.TaskWorkLogs.Update(taskWorkLog);
            return Save();
        }

        public bool SoftDeleteTaskWorkLog(int Id)
        {
            var taskWorkLog = _context.TaskWorkLogs.FirstOrDefault(tw => tw.Id == Id);
            if (taskWorkLog == null)
                return false;

            taskWorkLog.Status = false;
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }

     


    }
}