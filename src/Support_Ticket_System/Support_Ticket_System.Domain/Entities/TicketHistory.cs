
using Support_Ticket_System.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class TicketHistory : BaseModel
    {
        public long TicketId { get; set; }

        public long ActorId { get; set; }

        public string Action { get; set; } = string.Empty;

        // JSON stored as string
        public string? OldValue { get; set; }

        public string? NewValue { get; set; }

        // Navigation
        public Ticket Ticket { get; set; } = null!;

        public User Actor { get; set; } = null!;
    }
}
