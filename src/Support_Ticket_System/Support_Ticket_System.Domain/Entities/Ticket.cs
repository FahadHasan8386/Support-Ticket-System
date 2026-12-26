using Support_Ticket_System.Domain.Common;
using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class Ticket : BaseModel
    {
        public long UserId { get; set; }

        public long? AgentAssignedTo { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string CategorySlug { get; set; } = string.Empty;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        // Navigation
        public User User { get; set; } = null!;

        public User? AssignedAgent { get; set; }

        public TicketCategory Category { get; set; } = null!;

        public ICollection<TicketStorage> Storages { get; set; } = new List<TicketStorage>();

        public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();

        public ICollection<TicketAssignment> Assignments { get; set; } = new List<TicketAssignment>();

        public ICollection<TicketHistory> Histories { get; set; } = new List<TicketHistory>();

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public Feedback? Feedback { get; set; }
    }
}
