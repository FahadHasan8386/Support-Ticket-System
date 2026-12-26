using Support_Ticket_System.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class TicketReply : BaseModel
    {
        public long TicketId { get; set; }

        public long RepliedBy { get; set; }

        public string ReplyText { get; set; } = string.Empty;

        // Navigation
        public Ticket Ticket { get; set; } = null!;

        public User User { get; set; } = null!;

        public ICollection<TicketReplyStorage> Storages { get; set; } = new List<TicketReplyStorage>();
    }
}
