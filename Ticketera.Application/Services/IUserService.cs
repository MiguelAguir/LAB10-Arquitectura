using Ticketera.Application.DTOs;

namespace Ticketera.Application.Services
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<UserDto> CreateUserAsync(UserDto userDto, string password);
        Task<UserDto> AuthenticateAsync(string username, string password);
    }
}