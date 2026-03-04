using System;

namespace Systempracy.Models
{
    public class Assignment
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public Role Role { get; set; }
    }
}