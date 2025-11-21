using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Login
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}