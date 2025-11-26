namespace AreTheyHere.Core.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public bool IsOptedIn { get; set; }
        public DateTime? LastSeen { get; set; }
        public bool IsCurrentlyOnline { get; set; }
    }

    public class CreateEmployeeDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public string? DeviceMacAddress { get; set; }
        public bool IsOptedIn { get; set; } = true;
    }

    public class UpdateEmployeeDto
    {
        public string? Name { get; set; }
        public string? PhotoUrl { get; set; }
        public string? DeviceMacAddress { get; set; }
        public bool? IsOptedIn { get; set; }
    }
}
