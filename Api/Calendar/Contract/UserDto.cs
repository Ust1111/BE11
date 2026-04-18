using System.ComponentModel.DataAnnotations;

namespace Backend6.Api.Calendar.Contract
{
    public class CreateUserDto
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = "";
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
        
        // Password нет в таблице User! Удали или добавь поле в БД
        // [Required]
        // [MinLength(6)]
        // public string Password { get; set; } = "";
    }

    public class UpdateUserDto
    {
        [MaxLength(100)]
        public string? Username { get; set; }
        
        [EmailAddress]
        public string? Email { get; set; }
    }

    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}