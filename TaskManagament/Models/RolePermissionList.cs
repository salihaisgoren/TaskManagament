using System.Security;

namespace TaskManagament.Models
{
    public class RolePermissionList
    {
        public int Id { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public bool Status { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; }

        public int PermissionId { get; set; }
        public Permission Permission { get; set; }

        public int CreatedUserId { get; set; }
        public User CreatedUser { get; set; }

    }
}
