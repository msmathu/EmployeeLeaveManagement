namespace Madhusuthanan_.Models
{
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }

        // Employee who applied
        public int EmployeeId { get; set; }
        public User Employee { get; set; } = null!;

        // Leave type
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal Days { get; set; }

        public string Reason { get; set; } = "";

        public string Status { get; set; } = "Pending";

        // Manager who approved/declined
        public int? ManagerId { get; set; }
        public User? Manager { get; set; }

        public string? ManagerComment { get; set; }

        public DateTime SubmittedOn { get; set; }
        public DateTime LastModifiedOn { get; set; }
    }
}
