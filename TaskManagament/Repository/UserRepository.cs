using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Repository
{
    public class UserRepository:IUserRepository
    {
        private readonly DataContext _context;

        public UserRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<User> GetUsers()
        {
            return _context.Users
                .Where(tw => tw.Status == true)
                .Include(u => u.Role)
                .Include(u => u.CreatedUser)
                .OrderBy(u => u.Id)
                .ToList();
        }

        public User GetUser(int Id)
        {
            return _context.Users
                .Include(u => u.Role)
                .Include(u => u.CreatedUser)
                .FirstOrDefault(u => u.Id == Id && u.Status == true);
        }

        public User GetUserByEmail(string Email)
        {
            return _context.Users
                .Include(u => u.Role)
                .Include(u => u.CreatedUser)
                .FirstOrDefault(u => u.Email == Email && u.Status == true);
        }

        public ICollection<User> GetUsersByRoleId(int RoleId)
        {
            return _context.Users
                .Include(u => u.Role)
                .Where(u => u.RoleId == RoleId && u.Status == true)
                .ToList();
        }

        public ICollection<User> GetUsersByStatus(bool Status)
        {
            return _context.Users
                .Include(u => u.Role)
                .Where(u => u.Status == Status)
                .ToList();
        }

        public ICollection<User> GetUsersByCreatedUserId(int CreatedUserId)
        {
            return _context.Users
                .Include(u => u.Role)
                .Where(u => u.CreatedUserId == CreatedUserId && u.Status == true)
                .ToList();
        }

        public bool UserExists(int Id)
        {
            return _context.Users.Any(u => u.Id == Id && u.Status == true);
        }

        public bool CreateUser(User user)
        {
            _context.Users.Add(user);
            return Save();
        }

        public bool UpdateUser(User user)
        {
            _context.Users.Update(user);
            return Save();
        }

        public bool SoftDeleteUser(int Id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == Id && u.Status == true);
            if (user == null) return false;

            user.Status = false;
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }
    }
}
