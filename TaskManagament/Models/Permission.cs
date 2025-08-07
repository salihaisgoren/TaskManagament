namespace TaskManagament.Models
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public int CreatedUserId { get; set; }
        public User CreatedUser { get; set; }
        public ICollection<RolePermissionList> RolePermissionLists { get; set; }
        public bool Status { get; set; }
    }
}
