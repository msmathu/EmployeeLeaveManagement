using Madhusuthanan_.DB;
using Madhusuthanan_.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Madhusuthanan_.Controllers
{

    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string status = "All",
            DateTime? from = null, DateTime? to = null, string employeeName = null)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var vm = new DashboardViewModel
            {
                CurrentUserName = User.Identity!.Name ?? "",
                Role = role,
                Page = page,
                PageSize = pageSize
            };

            var query = _db.LeaveRequests.Include(l => l.Employee).Include(l => l.LeaveType).AsQueryable();

            if (role == "Employee") query = query.Where(l => l.EmployeeId == userId);
            if (!string.IsNullOrEmpty(employeeName)) query = query.Where(l => l.Employee.FullName.Contains(employeeName));
            if (from.HasValue) query = query.Where(l => l.FromDate >= from.Value);
            if (to.HasValue) query = query.Where(l => l.ToDate <= to.Value);
            if (!string.IsNullOrEmpty(status) && status != "All") query = query.Where(l => l.Status == status);

            vm.Total = await query.CountAsync();

            var items = await query
                .OrderByDescending(l => l.SubmittedOn)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(l => new LeaveRequestListItemVM
                {
                    LeaveRequestId = l.LeaveRequestId,
                    EmployeeName = l.Employee!.FullName,
                    LeaveType = l.LeaveType!.Name,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Days = l.Days,
                    Status = l.Status,
                    SubmittedOn = l.SubmittedOn
                })
                .ToListAsync();

            vm.Requests = items;
            return View(vm);
        }
    }
}
