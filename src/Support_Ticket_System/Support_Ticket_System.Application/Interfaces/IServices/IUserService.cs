using Support_Ticket_System.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Interfaces.IServices
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllUsersAsync();
        Task<UserResponseDto> UpdateUserRoleAsync(UpdateUserRoleDto dto, string modifiedBy);
    }
}
