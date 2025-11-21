using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }  // Ideally hashed

        [Required]
        public string Role { get; set; }  // Admin, Faculty, Student

        public DateTime? LastLogin { get; set; }

        public bool IsLocked { get; set; } = false;
    }
}