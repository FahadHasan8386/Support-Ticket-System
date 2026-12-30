using Support_Ticket_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Interfaces.IRepositories
{
    public interface ITicketRepository
    {
        Task<Ticket> CreateAsync(Ticket ticket);
        Task<Ticket?> GetByIdAsync(long id);
        Task<List<Ticket>> GetByUserIdAsync(long userId);
    }
}
