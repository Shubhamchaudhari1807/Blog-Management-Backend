using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Blog_Management_System_Backend.DTOs;
using Blog_Management_System_Backend.Services;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace Blog_Management_System_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize(Roles = "Admin")] // disabled for testing
    public class UserManagementController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(IUserService userService, ILogger<UserManagementController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        #region User Management

        /// <summary>
        /// Get all users with pagination
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;
                var result = await _userService.GetAllUsersAsync(page, pageSize);
                if (result.Success)
                {
                    _logger.LogInformation($"Users retrieved - Page: {page}, PageSize: {pageSize}");
                    return Ok(result);
                }
                return StatusCode(500, result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid user ID" });

                var result = await _userService.GetUserByIdAsync(id);
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving user with ID: {id}");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid input data",
                        errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                    });
                }

                var result = await _userService.CreateUserAsync(createUserDto);
                if (result.Success)
                {
                    _logger.LogInformation($"User created successfully: {createUserDto.Email}");
                    return CreatedAtAction(nameof(GetUserById), new { id = result.Data?.Id }, result);
                }

                return BadRequest(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid input data",
                        errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                    });
                }

                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid user ID" });

                var result = await _userService.UpdateUserAsync(id, updateUserDto);
                if (result.Success)
                {
                    _logger.LogInformation($"User updated successfully: ID {id}");
                    return Ok(result);
                }

                return result.Message == "User not found" ? NotFound(result) : BadRequest(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Error updating user with ID: {id}");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Delete a user
        /// </summary>
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid user ID" });

                var result = await _userService.DeleteUserAsync(id);
                if (result.Success)
                {
                    _logger.LogInformation($"User deleted successfully: ID {id}");
                    return Ok(result);
                }

                return result.Message == "User not found" ? NotFound(result) : BadRequest(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Error deleting user with ID: {id}");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        #endregion

        #region Author Management

        /// <summary>
        /// Get all authors with pagination
        /// </summary>
        [HttpGet("authors")]
        public async Task<IActionResult> GetAllAuthors([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;
                var result = await _userService.GetAllAuthorsAsync(page, pageSize);
                if (result.Success)
                {
                    _logger.LogInformation($"Authors retrieved - Page: {page}, PageSize: {pageSize}");
                    return Ok(result);
                }
                return StatusCode(500, result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error retrieving authors");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get author by ID
        /// </summary>
        [HttpGet("authors/{id}")]
        public async Task<IActionResult> GetAuthorById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid author ID" });

                var result = await _userService.GetAuthorByIdAsync(id);
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving author with ID: {id}");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Create a new author
        /// </summary>
        [HttpPost("authors")]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorDto createAuthorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid input data",
                        errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                    });
                }

                var result = await _userService.CreateAuthorAsync(createAuthorDto);
                if (result.Success)
                {
                    _logger.LogInformation($"Author created successfully: {createAuthorDto.Email}");
                    return CreatedAtAction(nameof(GetAuthorById), new { id = result.Data?.Id }, result);
                }

                return BadRequest(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating author");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Update an existing author
        /// </summary>
        [HttpPut("authors/{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] UpdateAuthorDto updateAuthorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid input data",
                        errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                    });
                }

                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid author ID" });

                var result = await _userService.UpdateAuthorAsync(id, updateAuthorDto);
                if (result.Success)
                {
                    _logger.LogInformation($"Author updated successfully: ID {id}");
                    return Ok(result);
                }

                return result.Message == "Author not found" ? NotFound(result) : BadRequest(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Error updating author with ID: {id}");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Delete an author
        /// </summary>
        [HttpDelete("authors/{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid author ID" });

                var result = await _userService.DeleteAuthorAsync(id);
                if (result.Success)
                {
                    _logger.LogInformation($"Author deleted successfully: ID {id}");
                    return Ok(result);
                }

                return result.Message == "Author not found" ? NotFound(result) : BadRequest(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Error deleting author with ID: {id}");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        #endregion
    }
}
