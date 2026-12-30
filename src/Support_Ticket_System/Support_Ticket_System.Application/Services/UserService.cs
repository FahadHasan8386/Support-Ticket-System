using Support_Ticket_System.Application.DTOs.Users;
using Support_Ticket_System.Application.Interfaces.IRepositories;
using Support_Ticket_System.Application.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                FullName = $"{u.FirstName} {u.LastName}",
                Email = u.Email,
                Role = u.Role.ToString()
            }).ToList();
        }

        public async Task<UserResponseDto> UpdateUserRoleAsync(UpdateUserRoleDto dto, string modifiedBy)
        {
            var user = await _userRepository.GetByIdAsync(dto.UserId);
            if (user == null)
                throw new Exception("User not found.");

            user.Role = dto.NewRole;
            user.ModifiedAt = DateTime.UtcNow;
            user.ModifiedBy = modifiedBy;

            await _userRepository.UpdateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }
    }
}
