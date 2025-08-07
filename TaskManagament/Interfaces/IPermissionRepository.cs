using TaskManagament.Models;

namespace TaskManagament.Interfaces
{
    public interface IPermissionRepository
    {
        ICollection<Permission> GetPermissions();
        Permission GetPermission(int Id);
        Permission GetPermissionByName(string Name);
        ICollection<Permission> GetPermissionsByStatus(bool Status);
        ICollection<Permission> GetPermissionsByCreatedUserId(int CreatedUserId);
        bool PermissionExists(int Id);
        bool CreatePermission(Permission permission);
        bool UpdatePermission(Permission permission);
        bool SoftDeletePermission(int Id);
        bool Save();
    }
}
