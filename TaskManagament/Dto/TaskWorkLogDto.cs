namespace TaskManagament.Dto
{
    public class TaskWorkLogDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string Description { get; set; }
        public double WorkTime { get; set; }
        public DateTime WorkDate { get; set; }
        public bool Status { get; set; }
        public int CreatedUserId { get; set; }
        public int UserId { get; set; }
        public int TaskId { get; set; }

        public string? CreatedUserName { get; set; }
        public string? UserName { get; set; }
        public string? TaskName { get; set; }

        public string? ProjectName { get; set; }
    }
}
