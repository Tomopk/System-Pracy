using System;

namespace Systempracy.Models
{
    public class ChangeHistoryEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string FieldChanged { get; set; } = string.Empty;
        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
    }
}