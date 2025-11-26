namespace AreTheyHere.Core.Entities
{
    public class NetworkDevice
    {
        public string MacAddress { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public string? Hostname { get; set; }
        public DateTime FirstSeen { get; set; }
        public DateTime LastSeen { get; set; }
        public bool IsConnected { get; set; }
    }
}
