namespace TaskManagementAPI.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;

        public int Priority { get; set; } = 1; //1=LOw , 2=Medium, 3=High

        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Foreign key to User

        public int UserId { get; set; }

        //navigation property to User

        public User User { get; set; } = null!;

    }
}
