using Madhusuthanan_.DB;
using Madhusuthanan_.Models;
using Madhusuthanan_.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Madhusuthanan_.Controllers
{
    [Authorize]
    public class LeaveRequestsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LeaveRequestsController(ApplicationDbContext db) => _db = db;

        // Create: GET
        public async Task<IActionResult> Create()
        {
            var vm = new LeaveRequestVM();
            await PopulateSelects(vm);
            // default dates
            vm.FromDate = DateTime.Today;
            vm.ToDate = DateTime.Today;
            vm.Days = 1;
            return View("CreateEdit", vm);
        }

        // Edit: GET
        public async Task<IActionResult> Edit(int id)
        {
            var lr = await _db.LeaveRequests.FindAsync(id);
            if (lr == null) return NotFound();
            if (lr.Status != "Pending") return BadRequest("Only pending requests can be edited");
            var vm = new LeaveRequestVM
            {
                LeaveRequestId = lr.LeaveRequestId,
                EmployeeId = lr.EmployeeId,
                LeaveTypeId = lr.LeaveTypeId,
                FromDate = lr.FromDate,
                ToDate = lr.ToDate,
                Days = lr.Days,
                Reason = lr.Reason
            };
            await PopulateSelects(vm);
            return View("CreateEdit", vm);
        }

        // Create/Edit: POST
        [HttpPost]
        public async Task<IActionResult> CreateEdit(LeaveRequestVM vm, string action = "submit")
        {
            if (!ModelState.IsValid) { await PopulateSelects(vm); return View(vm); }

            // date validation
            if (vm.ToDate < vm.FromDate)
            {
                ModelState.AddModelError(nameof(vm.ToDate), "To Date must be >= From Date");
                await PopulateSelects(vm);
                return View(vm);
            }

            // days auto-validate
            var calcDays = (decimal)((vm.ToDate - vm.FromDate).TotalDays + 1);
            if (vm.Days != calcDays)
            {
                ModelState.AddModelError(nameof(vm.Days), $"Days must match date range ({calcDays}).");
                await PopulateSelects(vm); return View(vm);
            }

            // overlapping check
            var conflicts = await _db.LeaveRequests
                .Where(l => l.EmployeeId == vm.EmployeeId
                            && (l.Status == "Approved" || l.Status == "Pending")
                            && !(l.ToDate < vm.FromDate || l.FromDate > vm.ToDate)
                            && (vm.LeaveRequestId == null || l.LeaveRequestId != vm.LeaveRequestId))
                .Select(l => l.LeaveRequestId).ToListAsync();

            if (conflicts.Any())
            {
                ModelState.AddModelError("", "Overlaps with requests: " + string.Join(", ", conflicts));
                await PopulateSelects(vm); return View(vm);
            }

            if (vm.LeaveRequestId.HasValue)
            {
                var existing = await _db.LeaveRequests.FindAsync(vm.LeaveRequestId.Value);
                if (existing == null) return NotFound();
                if (existing.Status != "Pending") return BadRequest("Only pending can be edited.");
                existing.LeaveTypeId = vm.LeaveTypeId;
                existing.FromDate = vm.FromDate;
                existing.ToDate = vm.ToDate;
                existing.Days = vm.Days;
                existing.Reason = vm.Reason;
                existing.LastModifiedOn = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            else
            {
                var lr = new LeaveRequest
                {
                    EmployeeId = vm.EmployeeId,
                    LeaveTypeId = vm.LeaveTypeId,
                    FromDate = vm.FromDate,
                    ToDate = vm.ToDate,
                    Days = vm.Days,
                    Reason = vm.Reason,
                    Status = "Pending",
                    SubmittedOn = DateTime.UtcNow,
                    LastModifiedOn = DateTime.UtcNow
                };
                _db.LeaveRequests.Add(lr);
                await _db.SaveChangesAsync();
            }

            TempData["Success"] = "Leave request saved";
            return RedirectToAction("Index", "Dashboard");
        }

        // Details
        public async Task<IActionResult> Details(int id)
        {
            var lr = await _db.LeaveRequests.Include(l => l.Employee).Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.LeaveRequestId == id);
            if (lr == null) return NotFound();

            var vm = new LeaveDetailsVM
            {
                LeaveRequestId = lr.LeaveRequestId,
                EmployeeName = lr.Employee!.FullName,
                LeaveType = lr.LeaveType!.Name,
                FromDate = lr.FromDate,
                ToDate = lr.ToDate,
                Days = lr.Days,
                Status = lr.Status,
                Reason = lr.Reason,
                ManagerComment = lr.ManagerComment,
                SubmittedOn = lr.SubmittedOn,
                LastModifiedOn = lr.LastModifiedOn
            };

            return View(vm);
        }

        // Withdraw (employee)
        [HttpPost]
        public async Task<IActionResult> Withdraw(int id)
        {
            var lr = await _db.LeaveRequests.FindAsync(id);
            if (lr == null) return NotFound();
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (lr.EmployeeId != userId) return Forbid();
            if (lr.Status != "Pending") return BadRequest("Only pending can be withdrawn.");

            lr.Status = "Withdrawn";
            lr.LastModifiedOn = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Request withdrawn";
            return RedirectToAction("Index", "Dashboard");
        }

        // Approve/Decline (manager) — action param = "approve" or "decline"
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> ApproveOrDecline(int leaveRequestId, string action, string managerComment)
        {
            if (string.IsNullOrWhiteSpace(managerComment)) { TempData["Error"] = "Manager comment is required."; return RedirectToAction("Details", new { id = leaveRequestId }); }

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var lr = await _db.LeaveRequests.FindAsync(leaveRequestId);
                if (lr == null) return NotFound();
                if (lr.Status != "Pending") { TempData["Error"] = "Request is not pending."; return RedirectToAction("Details", new { id = leaveRequestId }); }

                lr.ManagerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                lr.ManagerComment = managerComment;
                lr.LastModifiedOn = DateTime.UtcNow;

                if (action == "approve")
                {
                    lr.Status = "Approved";
                    // Update leave balances (for the years covered)
                    var year = lr.FromDate.Year;
                    var lb = await _db.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == lr.EmployeeId && b.LeaveTypeId == lr.LeaveTypeId && b.Year == year);
                    if (lb == null)
                    {
                        lb = new LeaveBalance
                        {
                            EmployeeId = lr.EmployeeId,
                            LeaveTypeId = lr.LeaveTypeId,
                            Year = year,
                            EntitlementDays = 0,
                            UsedDays = 0
                        };
                        _db.LeaveBalances.Add(lb);
                    }
                    lb.UsedDays += lr.Days;
                    // notification
                    _db.Notifications.Add(new Notification { UserId = lr.EmployeeId, Message = $"Your leave {lr.LeaveRequestId} was approved.", CreatedOn = DateTime.UtcNow });
                }
                else
                {
                    lr.Status = "Declined";
                    _db.Notifications.Add(new Notification { UserId = lr.EmployeeId, Message = $"Your leave {lr.LeaveRequestId} was declined. Reason: {managerComment}", CreatedOn = DateTime.UtcNow });
                }

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                TempData["Success"] = $"Request {action}d.";
                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Details", new { id = leaveRequestId });
            }
        }

        private async Task PopulateSelects(LeaveRequestVM vm)
        {
            // load leave types
            vm.LeaveTypes = await _db.LeaveTypes.Select(lt => new SelectListItem { Value = lt.LeaveTypeId.ToString(), Text = lt.Name }).ToListAsync();

            // employees: for manager show all; for employee show only self
            if (User.IsInRole("Manager"))
            {
                vm.EmployeeList = await _db.Users.Where(u => u.IsActive).Select(u => new SelectListItem { Value = u.UserId.ToString(), Text = u.FullName }).ToListAsync();
            }
            else
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var u = await _db.Users.Where(x => x.UserId == userId).Select(x => new SelectListItem { Value = x.UserId.ToString(), Text = x.FullName }).FirstAsync();
                vm.EmployeeList = new List<SelectListItem> { u };
                vm.EmployeeId = int.Parse(u.Value);
            }
        }
    }
}
