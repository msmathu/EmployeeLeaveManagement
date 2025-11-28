namespace Madhusuthanan_.ViewModels
{
    public class LeaveDetailsVM
    {
        public int LeaveRequestId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string LeaveType { get; set; } = null!;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal Days { get; set; }
        public string Status { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public string? ManagerComment { get; set; }
        public DateTime SubmittedOn { get; set; }
        public DateTime LastModifiedOn { get; set; }
    }
}
