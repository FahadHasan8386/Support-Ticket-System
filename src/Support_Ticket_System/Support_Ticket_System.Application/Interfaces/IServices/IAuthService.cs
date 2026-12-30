using Support_Ticket_System.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<AuthResponseDto> CreateSuperuserAsync(CreateSuperuserDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
