namespace Madhusuthanan_.ViewModels
{
    public class LeaveBalanceVM
    {
        public string LeaveType { get; set; } = null!;
        public decimal Entitlement { get; set; }
        public decimal Used { get; set; }
        public decimal Remaining => Entitlement - Used;
    }
}
