using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Enums
{
    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        Pending = 3,
        Resolved = 4,
        Closed = 5
    }
}
