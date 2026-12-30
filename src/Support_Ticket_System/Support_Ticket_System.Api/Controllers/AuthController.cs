using Microsoft.AspNetCore.Mvc;
using Support_Ticket_System.Application.DTOs.Auth;
using Support_Ticket_System.Application.Interfaces;
using Support_Ticket_System.Application.Interfaces.IServices;
namespace Support_Ticket_System.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("create-superuser")]
        public async Task<IActionResult> CreateSuperuser([FromBody] CreateSuperuserDto dto)
        {
            var result = await _authService.CreateSuperuserAsync(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            return Ok(result);
        }
    }
}
