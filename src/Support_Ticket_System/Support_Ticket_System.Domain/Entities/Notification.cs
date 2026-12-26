
using Support_Ticket_System.Domain.Common;
using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class Notification : BaseModel
    {
        public long TicketId { get; set; }

        public long UserId { get; set; }

        public string Message { get; set; } = string.Empty;

        public NotificationType Type { get; set; }

        public bool IsRead { get; set; }

        public DateTime? ReadAt { get; set; }

        // Navigation
        public Ticket Ticket { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}
