using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Support_Ticket_System.Application.DTOs.Users;
using Support_Ticket_System.Application.Interfaces.IServices;
using System.Security.Claims;

namespace Support_Ticket_System.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] //only admins can access these endpoints
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPut("role")]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleDto dto)
        {
            var modifiedBy = User.FindFirstValue(ClaimTypes.Email) ?? "Admin";
            var updatedUser = await _userService.UpdateUserRoleAsync(dto, modifiedBy);
            return Ok(updatedUser);
        }
    }
}
