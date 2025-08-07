using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Repository
{
    public class RolePermissionListRepository:IRolePermissionListRepository
    {
        private readonly DataContext _context;

        public RolePermissionListRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<RolePermissionList> GetRolePermissionLists()
        {
            return _context.RolePermissionLists
                .Where(tw => tw.Status == true)
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Include(rp => rp.CreatedUser)
                .ToList();
        }

        public RolePermissionList GetRolePermissionList(int Id)
        {
            return _context.RolePermissionLists
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Include(rp => rp.CreatedUser)
                .FirstOrDefault(rp => rp.Id == Id && rp.Status);
        }

        public ICollection<RolePermissionList> GetRolePermissionListsByRoleId(int RoleId)
        {
            return _context.RolePermissionLists
                .Include(rp => rp.Permission)
                .Include(rp => rp.CreatedUser)
                .Where(rp => rp.RoleId == RoleId && rp.Status)
                .ToList();
        }

        public ICollection<RolePermissionList> GetRolePermissionListsByPermissionId(int PermissionId)
        {
            return _context.RolePermissionLists
                .Include(rp => rp.Role)
                .Include(rp => rp.CreatedUser)
                .Where(rp => rp.PermissionId == PermissionId && rp.Status)
                .ToList();
        }

        public ICollection<RolePermissionList> GetRolePermissionListsByCreatedUserId(int CreatedUserId)
        {
            return _context.RolePermissionLists
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Where(rp => rp.CreatedUserId == CreatedUserId && rp.Status)
                .ToList();
        }

        public bool RolePermissionListExists(int Id)
        {
            return _context.RolePermissionLists.Any(rp => rp.Id == Id && rp.Status);
        }

        public bool CreateRolePermissionList(RolePermissionList rolePermissionList)
        {
            _context.RolePermissionLists.Add(rolePermissionList);
            return Save();
        }

        public bool UpdateRolePermissionList(RolePermissionList rolePermissionList)
        {
            _context.RolePermissionLists.Update(rolePermissionList);
            return Save();
        }

        public bool SoftDeleteRolePermissionList(int Id)
        {
            var rolePermissionList = _context.RolePermissionLists.FirstOrDefault(rp => rp.Id == Id);
            if (rolePermissionList == null) return false;

            rolePermissionList.Status = false;
            return Save();
        }

        public bool Save()
        {

            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }
    }
}
