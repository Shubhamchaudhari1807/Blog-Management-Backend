using Blog_Management_System_Backend.Common;
using Blog_Management_System_Backend.Data;
using Blog_Management_System_Backend.DTOs;
using Blog_Management_System_Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;

namespace Blog_Management_System_Backend.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDbContext context, IConfiguration configuration, ILogger<UserService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        // User Management
        public async Task<ApiResponse<PaginatedResponse<UserDto>>> GetAllUsersAsync(int page = 1, int pageSize = 10)
        {
            try
            {
                var totalCount = await _context.Users.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
                var users = await _context.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserDto
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email,
                        Role = u.Role,
                        CreatedAt = u.CreatedAt,
                        UpdatedAt = u.UpdatedAt
                    }).ToListAsync();

                var paginatedResponse = new PaginatedResponse<UserDto>
                {
                    Data = users,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    HasNextPage = page < totalPages,
                    HasPreviousPage = page > 1
                };

                return new ApiResponse<PaginatedResponse<UserDto>>
                {
                    Success = true,
                    Message = "Users retrieved successfully",
                    Data = paginatedResponse
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return new ApiResponse<PaginatedResponse<UserDto>>
                {
                    Success = false,
                    Message = "Failed to retrieve users",
                    Errors = new List<string> { "An error occurred while retrieving users" }
                };
            }
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "User not found",
                        Errors = new List<string> { "User does not exist" }
                    };
                }
                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Message = "User retrieved successfully",
                    Data = new UserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving user {id}");
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Failed to retrieve user",
                    Errors = new List<string> { "An error occurred while retrieving user" }
                };
            }
        }

        public async Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createUserDto)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Email == createUserDto.Email.ToLower()))
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "User with this email already exists",
                        Errors = new List<string> { "Email is already registered" }
                    };
                }
                var user = new User
                {
                    Name = createUserDto.Name,
                    Email = createUserDto.Email.ToLower(),
                    PasswordHash = HashPassword(createUserDto.Password),
                    Role = createUserDto.Role
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Message = "User created successfully",
                    Data = new UserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Failed to create user",
                    Errors = new List<string> { "An error occurred while creating user" }
                };
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "BlogSalt"));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "User not found",
                        Errors = new List<string> { "User does not exist" }
                    };
                }
                if (await _context.Users.AnyAsync(u => u.Email == updateUserDto.Email.ToLower() && u.Id != id))
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "Email is already taken",
                        Errors = new List<string> { "This email is already registered to another user" }
                    };
                }
                user.Name = updateUserDto.Name;
                user.Email = updateUserDto.Email.ToLower();
                user.Role = updateUserDto.Role;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Message = "User updated successfully",
                    Data = new UserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating user {id}");
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Failed to update user",
                    Errors = new List<string> { "An error occurred while updating user" }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "User not found",
                        Errors = new List<string> { "User does not exist" }
                    };
                }
                // Prevent deletion of the last admin user
                if (user.Role == UserRole.Admin && await _context.Users.CountAsync(u => u.Role == UserRole.Admin) <= 1)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Cannot delete the last admin user",
                        Errors = new List<string> { "At least one admin user must exist" }
                    };
                }
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "User deleted successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting user {id}");
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Failed to delete user",
                    Errors = new List<string> { "An error occurred while deleting user" }
                };
            }
        }

        // ---- Author Management methods as you have already written ----
        // Implement similarly: GetAllAuthorsAsync, GetAuthorByIdAsync, CreateAuthorAsync, UpdateAuthorAsync, DeleteAuthorAsync


        // Author Management

        public async Task<ApiResponse<PaginatedResponse<AuthorDto>>> GetAllAuthorsAsync(int page = 1, int pageSize = 10)
        {
            try
            {
                var totalCount = await _context.Authors.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
                var authors = await _context.Authors
                    .OrderByDescending(a => a.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new AuthorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Email = a.Email,
                        Bio = a.Bio,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt
                    })
                    .ToListAsync();

                var paginatedResponse = new PaginatedResponse<AuthorDto>
                {
                    Data = authors,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    HasNextPage = page < totalPages,
                    HasPreviousPage = page > 1
                };

                return new ApiResponse<PaginatedResponse<AuthorDto>>
                {
                    Success = true,
                    Message = "Authors retrieved successfully",
                    Data = paginatedResponse
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving authors");
                return new ApiResponse<PaginatedResponse<AuthorDto>>
                {
                    Success = false,
                    Message = "Failed to retrieve authors",
                    Errors = new List<string> { "An error occurred while retrieving authors" }
                };
            }
        }

        public async Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(int id)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    return new ApiResponse<AuthorDto>
                    {
                        Success = false,
                        Message = "Author not found",
                        Errors = new List<string> { "Author does not exist" }
                    };
                }
                return new ApiResponse<AuthorDto>
                {
                    Success = true,
                    Message = "Author retrieved successfully",
                    Data = new AuthorDto
                    {
                        Id = author.Id,
                        Name = author.Name,
                        Email = author.Email,
                        Bio = author.Bio,
                        CreatedAt = author.CreatedAt,
                        UpdatedAt = author.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving author {id}");
                return new ApiResponse<AuthorDto>
                {
                    Success = false,
                    Message = "Failed to retrieve author",
                    Errors = new List<string> { "An error occurred while retrieving author" }
                };
            }
        }

        public async Task<ApiResponse<AuthorDto>> CreateAuthorAsync(CreateAuthorDto createAuthorDto)
        {
            try
            {
                if (await _context.Authors.AnyAsync(a => a.Email == createAuthorDto.Email.ToLower()))
                {
                    return new ApiResponse<AuthorDto>
                    {
                        Success = false,
                        Message = "Author with this email already exists",
                        Errors = new List<string> { "Email is already registered" }
                    };
                }
                var author = new Author
                {
                    Name = createAuthorDto.Name,
                    Email = createAuthorDto.Email.ToLower(),
                    Bio = createAuthorDto.Bio,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Authors.Add(author);
                await _context.SaveChangesAsync();

                return new ApiResponse<AuthorDto>
                {
                    Success = true,
                    Message = "Author created successfully",
                    Data = new AuthorDto
                    {
                        Id = author.Id,
                        Name = author.Name,
                        Email = author.Email,
                        Bio = author.Bio,
                        CreatedAt = author.CreatedAt,
                        UpdatedAt = author.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating author");
                return new ApiResponse<AuthorDto>
                {
                    Success = false,
                    Message = "Failed to create author",
                    Errors = new List<string> { "An error occurred while creating author" }
                };
            }
        }

        public async Task<ApiResponse<AuthorDto>> UpdateAuthorAsync(int id, UpdateAuthorDto updateAuthorDto)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    return new ApiResponse<AuthorDto>
                    {
                        Success = false,
                        Message = "Author not found",
                        Errors = new List<string> { "Author does not exist" }
                    };
                }
                if (await _context.Authors.AnyAsync(a => a.Email == updateAuthorDto.Email.ToLower() && a.Id != id))
                {
                    return new ApiResponse<AuthorDto>
                    {
                        Success = false,
                        Message = "Email is already taken",
                        Errors = new List<string> { "This email is already registered to another author" }
                    };
                }
                author.Name = updateAuthorDto.Name;
                author.Email = updateAuthorDto.Email.ToLower();
                author.Bio = updateAuthorDto.Bio;
                author.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return new ApiResponse<AuthorDto>
                {
                    Success = true,
                    Message = "Author updated successfully",
                    Data = new AuthorDto
                    {
                        Id = author.Id,
                        Name = author.Name,
                        Email = author.Email,
                        Bio = author.Bio,
                        CreatedAt = author.CreatedAt,
                        UpdatedAt = author.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating author {id}");
                return new ApiResponse<AuthorDto>
                {
                    Success = false,
                    Message = "Failed to update author",
                    Errors = new List<string> { "An error occurred while updating author" }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteAuthorAsync(int id)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Author not found",
                        Errors = new List<string> { "Author does not exist" }
                    };
                }
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Author deleted successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting author {id}");
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Failed to delete author",
                    Errors = new List<string> { "An error occurred while deleting author" }
                };
            }
        }

    }
}
