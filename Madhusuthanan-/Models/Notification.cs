namespace Madhusuthanan_.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string Message { get; set; } = "";
        public bool IsRead { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
