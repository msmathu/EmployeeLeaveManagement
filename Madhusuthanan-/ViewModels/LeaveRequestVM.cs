
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Madhusuthanan_.ViewModels
{
    public class LeaveRequestVM
    {
        public int? LeaveRequestId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime FromDate { get; set; } = DateTime.Today;

        [Required, DataType(DataType.Date)]
        public DateTime ToDate { get; set; } = DateTime.Today;

        [Range(0.5, 365)]
        public decimal Days { get; set; } = 1;

        [Required, MinLength(10)]
        public string Reason { get; set; } = null!;

        public List<SelectListItem>? EmployeeList { get; set; }
        public List<SelectListItem>? LeaveTypes { get; set; }
    }
}
