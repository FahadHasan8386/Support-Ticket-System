

using Support_Ticket_System.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class TicketStorage : BaseModel
    {
        public long TicketId { get; set; }

        public string Url { get; set; } = string.Empty;

        // Navigation
        public Ticket Ticket { get; set; } = null!;
    }
}
