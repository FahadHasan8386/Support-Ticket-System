using Microsoft.EntityFrameworkCore;
using Support_Ticket_System.Application.Interfaces.IRepositories;
using Support_Ticket_System.Domain.Entities;
using Support_Ticket_System.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;


namespace Support_Ticket_System.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _context;

        public AuthRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email && !u.IsDeleted);
        }

        public async Task<User?> GetUserWithAccountByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
        }

        public async Task<User> CreateUserWithAccountAsync(User user, Account account)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            account.UserId = user.Id;
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return user;
        }
    }
}
