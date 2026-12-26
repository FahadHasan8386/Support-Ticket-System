using Support_Ticket_System.Domain.Common;
using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class User : BaseModel
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Handle { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public bool EmailVerified { get; set; }

        public bool PhoneVerified { get; set; }

        public UserRole Role { get; set; }

        // Navigation Properties
        public ICollection<Account> Accounts { get; set; } = new List<Account>();

        public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();

        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();

        public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();

        public ICollection<TicketAssignment> Assignments { get; set; } = new List<TicketAssignment>();

        public ICollection<TicketAssignment> AssignedBy { get; set; } = new List<TicketAssignment>();

        public ICollection<TicketHistory> TicketHistories { get; set; } = new List<TicketHistory>();

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public ICollection<Feedback> GivenFeedbacks { get; set; } = new List<Feedback>();
    }
}
