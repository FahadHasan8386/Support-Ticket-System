using Support_Ticket_System.Domain.Common;
using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Domain.Entities
{
    public class Account : BaseModel
    {
        public long UserId { get; set; }

        public AccountProvider Provider { get; set; }

        public string ProviderAccountId { get; set; } = string.Empty;

        public string? PasswordHash { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
