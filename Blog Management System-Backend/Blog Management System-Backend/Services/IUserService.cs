using Blog_Management_System_Backend.Common;
using Blog_Management_System_Backend.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Blog_Management_System_Backend.Services
{
    public interface IUserService
    {
        // User Management
        Task<ApiResponse<PaginatedResponse<UserDto>>> GetAllUsersAsync(int page = 1, int pageSize = 10);
        Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createUserDto);
        Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<ApiResponse<bool>> DeleteUserAsync(int id);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);

        // Author Management
        Task<ApiResponse<PaginatedResponse<AuthorDto>>> GetAllAuthorsAsync(int page = 1, int pageSize = 10);
        Task<ApiResponse<AuthorDto>> CreateAuthorAsync(CreateAuthorDto createAuthorDto);
        Task<ApiResponse<AuthorDto>> UpdateAuthorAsync(int id, UpdateAuthorDto updateAuthorDto);
        Task<ApiResponse<bool>> DeleteAuthorAsync(int id);
        Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(int id);

        // (Optional) You may define Provider methods if needed
        // Task<ApiResponse<PaginatedResponse<ProviderDto>>> GetAllProvidersAsync(int page = 1, int pageSize = 10);
        // Task<ApiResponse<ProviderDto>> CreateProviderAsync(CreateProviderDto createProviderDto);
        // Task<ApiResponse<ProviderDto>> UpdateProviderAsync(int id, UpdateProviderDto updateProviderDto);
        // Task<ApiResponse<bool>> DeleteProviderAsync(int id);
        // Task<ApiResponse<ProviderDto>> GetProviderByIdAsync(int id);
    }
}
