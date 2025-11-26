namespace AreTheyHere.Core.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? PhotoUrl { get; set; } = string.Empty;
        public string? DeviceMacAddress { get; set; } = string.Empty;
        public bool IsOptedIn { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastSeenAt { get; set; }
    }
}
