using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Ticketera.Application.DTOs;
using Ticketera.Domain.Entities;
using Ticketera.Domain.Interfaces;

namespace Ticketera.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public UserService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }
        public async Task<UserDto> CreateUserAsync(UserDto userDto, string password)
        {
            var existingUser = await _unitOfWork.Users.GetByUsernameAsync(userDto.Username);
            if (existingUser != null)
                throw new InvalidOperationException("Usuario ya existe");

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Username = userDto.Username,
                Email = userDto.Email,
                PasswordHash = HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);

            foreach (var roleName in userDto.Roles)
            {
                var role = (await _unitOfWork.Roles.FindAsync(r => r.RoleName == roleName)).FirstOrDefault();
                if (role == null)
                {
                    role = new Role { RoleId = Guid.NewGuid(), RoleName = roleName };
                    await _unitOfWork.Roles.AddAsync(role);
                }

                var userRole = new UserRole
                {
                    UserId = user.UserId,
                    RoleId = role.RoleId,
                    AssignedAt = DateTime.UtcNow
                };
                await _unitOfWork.UserRoles.AddAsync(userRole);
            }

            await _unitOfWork.SaveChangesAsync();

            var token = GenerateJwtToken(user, userDto.Roles);

            userDto.UserId = user.UserId;
            userDto.Token = token;

            return userDto;
        }

        public async Task<UserDto> AuthenticateAsync(string username, string password)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(username);
            if (user == null || !VerifyPassword(password, user.PasswordHash))
                throw new UnauthorizedAccessException("Credenciales inválidas");

            var userRoles = await _unitOfWork.UserRoles.FindAsync(ur => ur.UserId == user.UserId);
            var roles = new List<string>();
            foreach (var userRole in userRoles)
            {
                var role = await _unitOfWork.Roles.GetByIdAsync(userRole.RoleId);
                if (role != null)
                    roles.Add(role.RoleName);
            }

            var token = GenerateJwtToken(user, roles);
            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = roles,
                Token = token 
            };
        }

        public async Task<UserDto> GetUserByIdAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);

            var userRoles = await _unitOfWork.UserRoles.FindAsync(ur => ur.UserId == id);
            var roles = new List<string>();
            foreach (var userRole in userRoles)
            {
                var role = await _unitOfWork.Roles.GetByIdAsync(userRole.RoleId);
                if (role != null)
                    roles.Add(role.RoleName);
            }
            var token = GenerateJwtToken(user, roles);
            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = roles,
                Token = token
            };
        }

        // Métodos privados (ya estaban, pero asegurados)
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }

        private string GenerateJwtToken(User user, List<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"] 
                ?? throw new InvalidOperationException("Jwt:Key no está configurada en appsettings.json")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}