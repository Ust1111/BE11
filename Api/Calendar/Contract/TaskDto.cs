using System.ComponentModel.DataAnnotations;

namespace Backend6.Api.Calendar.Contract
{
    public class CreateTaskDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = "";
        
        public string? Description { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public bool IsCompleted { get; set; }
        
        public int? CategoryId { get; set; }
    }

    public class UpdateTaskDto
    {
        [MaxLength(200)]
        public string? Title { get; set; }
        
        public string? Description { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public bool? IsCompleted { get; set; }
        
        public int? CategoryId { get; set; }
    }

    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}