using System.ComponentModel.DataAnnotations;

namespace ToDoList.Dtos
{
    public class TasksDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
