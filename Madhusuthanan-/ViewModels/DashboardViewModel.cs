namespace Madhusuthanan_.ViewModels
{
    public class DashboardViewModel
    {
        public List<LeaveRequestListItemVM> Requests { get; set; } = new();
        public string CurrentUserName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int Total { get; set; } = 0;

        // Filter fields
        public string? EmployeeName { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
    }
}
