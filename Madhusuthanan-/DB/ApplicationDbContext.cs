using Madhusuthanan_.Models;
using Microsoft.EntityFrameworkCore;

namespace Madhusuthanan_.DB
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts) : base(opts) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<LeaveType> LeaveTypes { get; set; } = null!;
        public DbSet<LeaveRequest> LeaveRequests { get; set; } = null!;
        public DbSet<LeaveBalance> LeaveBalances { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<AuditLog> AuditLog { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // Unique constraint for Leave Balance
            mb.Entity<LeaveBalance>()
              .HasIndex(lb => new { lb.EmployeeId, lb.LeaveTypeId, lb.Year })
              .IsUnique();

            // LeaveRequest → Employee (many-to-one)
            mb.Entity<LeaveRequest>()
                .HasOne(lr => lr.Employee)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(lr => lr.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // LeaveRequest → Manager (many-to-one)
            mb.Entity<LeaveRequest>()
                .HasOne(lr => lr.Manager)
                .WithMany(u => u.ManagedLeaveRequests)
                .HasForeignKey(lr => lr.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
