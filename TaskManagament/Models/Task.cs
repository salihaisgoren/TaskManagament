namespace TaskManagament.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public int AssignedId { get; set; }
        public int AuthorId { get; set; }
        public bool Status { get; set; }
        public string Description { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }
        public User Assigned { get; set; }
        public User Author { get; set; }
        public int CreatedUserId { get; set; }
        public User CreatedUser { get; set; }

        public ICollection<TaskWorkLog> TaskWorkLogs { get; set; }

    }
}
