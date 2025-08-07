using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Repository
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly DataContext _context;
        public PermissionRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<Permission> GetPermissions()
        {
            return _context.Permissions
                .Include(p => p.CreatedUser)
                .Include(p => p.RolePermissionLists)
                .OrderBy(p => p.Id)
                .Where(tw => tw.Status == true)
                .ToList();
        }

        public Permission GetPermission(int Id)
        {
            return _context.Permissions
                .Include(p => p.CreatedUser)
                .Include(p => p.RolePermissionLists)
                .FirstOrDefault(p => p.Id == Id);
        }

        public Permission GetPermissionByName(string Name)
        {
            return _context.Permissions
                .FirstOrDefault(p => p.Name == Name);
        }

        public ICollection<Permission> GetPermissionsByStatus(bool Status)
        {
            return _context.Permissions
                .Where(p => p.Status == Status)
                .ToList();
        }

        public ICollection<Permission> GetPermissionsByCreatedUserId(int CreatedUserId)
        {
            return _context.Permissions
                .Where(p => p.CreatedUserId == CreatedUserId)
                .ToList();
        }

        public bool PermissionExists(int Id)
        {
            return _context.Permissions.Any(p => p.Id == Id);
        }

        public bool CreatePermission(Permission permission)
        {
            _context.Permissions.Add(permission);
            return Save();
        }

        public bool UpdatePermission(Permission permission)
        {
            _context.Permissions.Update(permission);
            return Save();
        }

        public bool SoftDeletePermission(int Id)
        {
            var permission = _context.Permissions.FirstOrDefault(p => p.Id == Id);
            if (permission == null)
                return false;

            permission.Status = false;
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }
    }


}
