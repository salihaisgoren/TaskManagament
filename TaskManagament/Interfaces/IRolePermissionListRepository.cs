using TaskManagament.Models;

namespace TaskManagament.Interfaces
{
    public interface IRolePermissionListRepository
    {
        ICollection<RolePermissionList> GetRolePermissionLists();
        RolePermissionList GetRolePermissionList(int Id);
        ICollection<RolePermissionList> GetRolePermissionListsByRoleId(int RoleId);
        ICollection<RolePermissionList> GetRolePermissionListsByPermissionId(int PermissionId);
        ICollection<RolePermissionList> GetRolePermissionListsByCreatedUserId(int CreatedUserId);
        bool RolePermissionListExists(int Id);
        bool CreateRolePermissionList(RolePermissionList rolePermissionList);
        bool UpdateRolePermissionList(RolePermissionList rolePermissionList);
        bool SoftDeleteRolePermissionList(int Id);
        bool Save();
    }
}
