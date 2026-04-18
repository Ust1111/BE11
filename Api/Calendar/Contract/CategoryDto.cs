using System.ComponentModel.DataAnnotations;

namespace Backend6.Api.Calendar.Contract
{
    public class CreateCategoryDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = "";
        
        public string? Color { get; set; }
    }

    public class UpdateCategoryDto
    {
        [MaxLength(50)]
        public string? Name { get; set; }
        
        public string? Color { get; set; }
    }

    public class CategoryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Color { get; set; }
        public int UserId { get; set; }
    }
}