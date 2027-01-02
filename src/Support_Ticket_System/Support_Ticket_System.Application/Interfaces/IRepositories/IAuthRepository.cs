using Support_Ticket_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Interfaces.IRepositories
{
    public interface IAuthRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task<User?> GetUserWithAccountByEmailAsync(string email);
        Task<User> CreateUserWithAccountAsync(User user, Account account);
    }
}
