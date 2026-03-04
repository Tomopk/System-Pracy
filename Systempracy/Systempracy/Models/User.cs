using System;

namespace Systempracy.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public Role Role { get; set; }
    }
}