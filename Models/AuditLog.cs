using System;
using System.Collections.Generic;

namespace ConsoleApp1.Models
{
    public partial class AuditLog
    {
        public int Id { get; set; }

        public string LogMessage { get; set; } = null!;

        public DateTime? DateTriggered { get; set; }
    }

}
