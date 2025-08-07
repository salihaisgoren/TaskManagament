using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Repository
{
    public class RoleRepository:IRoleRepository
    {
        private readonly DataContext _context;

        public RoleRepository(DataContext context)
        {
            _context = context;
        }

        public bool CreateRole(Role role)
        {
            _context.Roles.Add(role);
            return Save();
        }

        public Role GetRole(int Id)
        {
            return _context.Roles
                .Include(r => r.CreatedUser)
                .Include(r => r.Users)
                .Include(r => r.RolePermissionLists)
                .FirstOrDefault(r => r.Id == Id);
        }

        public Role GetRoleByName(string Name)
        {
            return _context.Roles.FirstOrDefault(r => r.Name == Name);
        }

        public ICollection<Role> GetRoles()
        {
            return _context.Roles
                .Include(r => r.CreatedUser)
                .Include(r => r.Users)
                .Include(r => r.RolePermissionLists)
                .OrderBy(r => r.Id)
                .Where(tw => tw.Status == true)
                .ToList();
        }

        public bool RoleExists(int Id)
        {
            return _context.Roles.Any(r => r.Id == Id);
        }

        public bool UpdateRole(Role role)
        {
            _context.Roles.Update(role);
            return Save();
        }

        public bool SoftDeleteRole(int Id)
        {
            var role = _context.Roles.FirstOrDefault(r => r.Id == Id);

            if (role == null)
                return false;

            role.Status = false; 
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }
    }
}

