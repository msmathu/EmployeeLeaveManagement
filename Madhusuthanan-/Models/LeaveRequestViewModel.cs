using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Madhusuthanan_.Models
{
    public class LeaveRequestViewModel
    {
        public int? LeaveRequestId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        [Range(0.5, 365)]
        public decimal Days { get; set; }

        [Required, MinLength(10)]
        public string Reason { get; set; } = null!;

        // For managers selecting employee
        public IList<SelectListItem>? Employees { get; set; }
        public IList<SelectListItem>? LeaveTypes { get; set; }
    }
}
