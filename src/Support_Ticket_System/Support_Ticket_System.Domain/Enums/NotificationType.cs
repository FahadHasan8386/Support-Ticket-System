using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Enums
{
    public enum NotificationType
    {
        TicketCreated = 1,
        TicketAssigned = 2,
        TicketReplied = 3,
        TicketStatusChanged = 4,
        TicketResolved = 5
    }
}
