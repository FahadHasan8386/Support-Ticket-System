using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Support_Ticket_System.Application.DTOs.Auth;
using Support_Ticket_System.Application.Interfaces.IRepositories;
using Support_Ticket_System.Application.Interfaces.IServices;
using Support_Ticket_System.Domain.Entities;
using Support_Ticket_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _config;

        public AuthService(IAuthRepository authRepository, IConfiguration config)
        {
            _authRepository = authRepository;
            _config = config;
        }

        public async Task<AuthResponseDto> CreateSuperuserAsync(CreateSuperuserDto dto)
        {
            if (await _authRepository.EmailExistsAsync(dto.Email))
                throw new Exception("Email already exists.");

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Handle = dto.Handle,
                Email = dto.Email,
                Phone = dto.Phone,
                EmailVerified = true,
                Role = UserRole.Admin 
            };

            var account = new Account
            {
                Provider = AccountProvider.Local, 
                ProviderAccountId = dto.Email,
                PasswordHash = HashPassword(dto.Password)
            };

            var createdUser = await _authRepository.CreateUserWithAccountAsync(user, account);
            return BuildAuthResponse(createdUser);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _authRepository.GetUserWithAccountByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Invalid email or password.");

            var localAccount = user.Accounts.FirstOrDefault(a => a.Provider == AccountProvider.Local);
            if (localAccount == null || localAccount.PasswordHash != HashPassword(dto.Password))
                throw new Exception("Invalid email or password.");

            return BuildAuthResponse(user);
        }

        private AuthResponseDto BuildAuthResponse(User user)
        {
            var key = _config["Jwt:Key"] ?? "SuperSecretKeyForSupportTicketSystem2026!";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "SupportTicketApi",
                audience: _config["Jwt:Audience"] ?? "SupportTicketClient",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = user.Role.ToString(),
                Token = new JwtSecurityTokenHandler().WriteToken(token)
            };
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
