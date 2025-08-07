namespace TaskManagament.Models
{
    public class TaskWorkLog
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string Description { get; set; }
        public double WorkTime { get; set; }
        public DateTime WorkDate { get; set; }
        public bool Status { get; set; }
        public int TaskId { get; set; }
        public Task Task { get; set; }
        public int CreatedUserId { get; set; }
        public int UserId { get; set; }
        public User CreatedUser { get; set; }
        public User User { get; set; }
    }
}
