using System.ComponentModel.DataAnnotations;

namespace Madhusuthanan_.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [Required]
        public string FullName { get; set; } = "";

        [Required]
        public string Role { get; set; } = ""; 

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; }

        // Navigation
        public ICollection<LeaveRequest>? LeaveRequests { get; set; }
        public ICollection<LeaveRequest>? ManagedLeaveRequests { get; set; }
    }
}
