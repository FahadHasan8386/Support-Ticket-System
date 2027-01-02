using Support_Ticket_System.Application.DTOs.Tickets;
using Support_Ticket_System.Application.Interfaces.IRepositories;
using Support_Ticket_System.Application.Interfaces.IServices;
using Support_Ticket_System.Domain.Entities;
using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<TicketResponseDto> CreateTicketAsync(long userId, CreateTicketDto dto)
        {
            var ticket = new Ticket
            {
                UserId = userId,
                Title = dto.Title,
                Description = dto.Description,
                CategorySlug = dto.CategorySlug,
                Priority = dto.Priority,
                Status = TicketStatus.Open,
                CreatedBy = userId.ToString()
            };

            if (dto.AttachmentUrls != null && dto.AttachmentUrls.Any())
            {
                foreach (var url in dto.AttachmentUrls)
                {
                    ticket.Storages.Add(new TicketStorage { Url = url });
                }
            }

            ticket.Histories.Add(new TicketHistory
            {
                ActorId = userId,
                Action = "TicketCreated",
                NewValue = $"{{\"Status\":\"Open\",\"Priority\":\"{dto.Priority}\"}}"
            });

            var created = await _ticketRepository.CreateAsync(ticket);

            return new TicketResponseDto
            {
                Id = created.Id,
                UserId = created.UserId,
                Title = created.Title,
                Description = created.Description,
                CategorySlug = created.CategorySlug,
                Status = created.Status.ToString(),
                Priority = created.Priority.ToString(),
                CreatedAt = created.CreatedAt
            };
        }

        public async Task<List<TicketResponseDto>> GetMyTicketsAsync(long userId)
        {
            var tickets = await _ticketRepository.GetByUserIdAsync(userId);
            return tickets.Select(t => new TicketResponseDto
            {
                Id = t.Id,
                UserId = t.UserId,
                Title = t.Title,
                Description = t.Description,
                CategorySlug = t.CategorySlug,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                CreatedAt = t.CreatedAt
            }).ToList();
        }
    }
}
