using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.DTOs.Users
{
    public class UpdateUserRoleDto
    {
        public long UserId { get; set; }
        public UserRole NewRole { get; set; } // Customer=1, Agent=2, Admin=3
    }
}
