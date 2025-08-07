using TaskManagament.Models;

namespace TaskManagament.Interfaces
{
    public interface IUserRepository
    {
        ICollection<User> GetUsers();
        User GetUser(int Id);
        User GetUserByEmail(string Email);
        ICollection<User> GetUsersByRoleId(int RoleId);
        ICollection<User> GetUsersByStatus(bool Status);
        ICollection<User> GetUsersByCreatedUserId(int CreatedUserId);
        bool UserExists(int Id);
        bool CreateUser(User user);
        bool UpdateUser(User user);
        bool SoftDeleteUser(int Id);
        bool Save();
    }
}
