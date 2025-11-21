using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class SignUp
    {
        [Required]
        public int StudentId { get; set; }  // Connects user to student record

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }  // Admin, Faculty, Student
    }
}