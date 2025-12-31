namespace MiniSiem.Api.Models
{
    public class LogEvent
    {
        public int Id { get; set; }

        public DateTime TimestampUtc { get; set; }

        public string Source { get; set; } = string.Empty;

        public string? Username { get; set; }

        public string? IpAddress { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = "Info";
    }
}
