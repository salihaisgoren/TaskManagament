namespace TaskManagament.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
        public int RoleId { get; set; }
        public int CreatedUserId { get; set; }
        public User CreatedUser { get; set; }
        public ICollection<User> CreatedUsers { get; set; }
        public ICollection<Project> CreatedProjects { get; set; }
        public ICollection<Task> CreatedTasks { get; set; }
        public ICollection<Task> AssignedTasks { get; set; }
        public ICollection<Task> AuthoredTasks { get; set; }
        public ICollection<TaskWorkLog> WorkLogs { get; set; }
        public ICollection<TaskWorkLog> CreatedTaskWorkLogs { get; set; }
        public ICollection<Permission> CreatedPermissions { get; set; }
        public ICollection<Role> CreatedRoles { get; set; }
        public ICollection<RolePermissionList> CreatedRolePermissionLists { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public bool Status { get; set; }

    }
}
