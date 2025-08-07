using TaskManagament.Models;

namespace TaskManagament.Interfaces
{
    public interface IRoleRepository
    {
        ICollection<Role> GetRoles();
        Role GetRole(int Id);
        Role GetRoleByName(string Name);
        bool RoleExists(int Id);
        bool CreateRole(Role role);
        bool UpdateRole(Role role);
        bool SoftDeleteRole(int Id);
        bool Save();
    }
}
