using Support_Ticket_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(long id);
        Task<List<User>> GetAllAsync();
        Task UpdateAsync(User user);
    }
}
