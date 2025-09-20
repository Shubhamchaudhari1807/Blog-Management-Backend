using Blog_Management_System_Backend.DTOs;
using Blog_Management_System_Backend.Models;

namespace Blog_Management_System_Backend.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> GetUserByIdAsync(int userId);
        Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto);
        string GenerateJwtToken(User user);
    }
}
