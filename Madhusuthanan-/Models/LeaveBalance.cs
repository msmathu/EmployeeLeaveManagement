namespace Madhusuthanan_.Models
{
    public class LeaveBalance
    {
        public int LeaveBalanceId { get; set; }

        public int EmployeeId { get; set; }
        public User Employee { get; set; } = null!;

        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;

        public int Year { get; set; }
        public decimal EntitlementDays { get; set; }
        public decimal UsedDays { get; set; }
    }
}
