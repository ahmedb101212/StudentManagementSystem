using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }
        public string Address { get; set; }

        [Required]
        public string Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [NotMapped]
        public int Age => DateOfBirth.HasValue
            ? (int)((DateTime.Now - DateOfBirth.Value).TotalDays / 365.25)
            : 0;

        public string Major { get; set; }  // Previously Designation
        public DateTime? EnrollmentDate { get; set; }  // Previously HireDate

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        [JsonIgnore]
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}