using Support_Ticket_System.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class Feedback : BaseModel
    {
        public long TicketId { get; set; }

        public long UserId { get; set; }

        public long AgentAssignedTo { get; set; }

        public int Star { get; set; }

        public string? FeedbackText { get; set; }

        // Navigation
        public Ticket Ticket { get; set; } = null!;

        public User User { get; set; } = null!;

        public User Agent { get; set; } = null!;
    }
}
