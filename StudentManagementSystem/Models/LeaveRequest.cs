using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string LeaveType { get; set; }  // e.g., Sick, Casual, Academic

        public string Reason { get; set; }

        public string Status { get; set; }

        public DateTime AppliedOn { get; set; } = DateTime.Now;
    }
}