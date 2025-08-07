using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagament.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public bool Status { get; set; }
        public int CreatedUserId { get; set; }
        public User CreatedUser { get; set; }
        public ICollection<User>Users { get; set; }
        public ICollection<RolePermissionList> RolePermissionLists { get; set; }

    }
}
