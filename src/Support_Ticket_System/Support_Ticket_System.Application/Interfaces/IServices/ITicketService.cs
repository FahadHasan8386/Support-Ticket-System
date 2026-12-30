using Support_Ticket_System.Application.DTOs.Tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Interfaces.IServices
{
    public interface ITicketService
    {
        Task<TicketResponseDto> CreateTicketAsync(long userId, CreateTicketDto dto);
        Task<List<TicketResponseDto>> GetMyTicketsAsync(long userId);
    }
}
