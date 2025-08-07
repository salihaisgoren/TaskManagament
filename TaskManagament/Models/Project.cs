namespace TaskManagament.Models
{
    public class Project
    {
        public int Id { get; set; }   
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public bool Status { get; set; }
        public int CreatedUserId { get; set; }  
        public User CreatedUser { get; set; }
        public ICollection<Task>Tasks { get; set; }

    }
}
