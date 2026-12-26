using Support_Ticket_System.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class TicketAssignment : BaseModel
    {
        public long TicketId { get; set; }

        public long AgentId { get; set; }

        public long AssignedBy { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AcceptedAt { get; set; }

        public DateTime? RejectedAt { get; set; }

        public DateTime? EndedAt { get; set; }

        // Navigation
        public Ticket Ticket { get; set; } = null!;

        public User Agent { get; set; } = null!;

        public User AssignedByUser { get; set; } = null!;
    }
}
