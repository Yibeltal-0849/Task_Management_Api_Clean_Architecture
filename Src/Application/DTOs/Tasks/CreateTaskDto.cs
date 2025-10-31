namespace Task_Management.Application.DTOs.Task
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public int? AssignedTo { get; set; }
        public string? Status { get; set; } = "Pending";
        public DateTime? DueDate { get; set; }
    }
}
