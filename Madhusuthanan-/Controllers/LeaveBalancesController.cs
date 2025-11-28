using Madhusuthanan_.DB;
using Madhusuthanan_.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;

namespace Madhusuthanan_.Controllers
{
    [Authorize]
    public class LeaveBalancesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LeaveBalancesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(int? employeeId)
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (role == "Employee") employeeId = currentUserId;
            if (!employeeId.HasValue) return BadRequest("Employee must be selected");

            int year = DateTime.UtcNow.Year;
            var balances = await _db.LeaveBalances.Include(lb => lb.LeaveType)
                .Where(lb => lb.EmployeeId == employeeId.Value && lb.Year == year)
                .Select(lb => new LeaveBalanceVM
                {
                    LeaveType = lb.LeaveType!.Name,
                    Entitlement = lb.EntitlementDays,
                    Used = lb.UsedDays
                }).ToListAsync();

            return View(balances);
        }

        public async Task<FileResult> ExportCsv(DateTime? from, DateTime? to)
        {
            var q = _db.LeaveRequests.Include(l => l.Employee).Include(l => l.LeaveType).AsQueryable();
            if (from.HasValue) q = q.Where(r => r.FromDate >= from.Value);
            if (to.HasValue) q = q.Where(r => r.ToDate <= to.Value);

            var rows = await q.Select(r => new {
                r.LeaveRequestId,
                Employee = r.Employee!.FullName,
                Type = r.LeaveType!.Name,
                From = r.FromDate,
                To = r.ToDate,
                r.Days,
                r.Status,
                r.SubmittedOn
            }).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("RequestId,Employee,Type,From,To,Days,Status,SubmittedOn");
            foreach (var r in rows)
            {
                sb.AppendLine($"{r.LeaveRequestId},\"{r.Employee}\",\"{r.Type}\",{r.From:yyyy-MM-dd},{r.To:yyyy-MM-dd},{r.Days},{r.Status},{r.SubmittedOn:yyyy-MM-dd HH:mm}");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"leave_requests_{DateTime.UtcNow:yyyyMMdd}.csv");
        }
    }
}
