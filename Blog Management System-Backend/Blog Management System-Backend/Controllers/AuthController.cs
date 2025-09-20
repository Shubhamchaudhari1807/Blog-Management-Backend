using Blog_Management_System_Backend.DTOs;
using Blog_Management_System_Backend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog_Management_System_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        /// <param name="registerDto">User registration data</param>
        /// <returns>JWT token and user information</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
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

                var result = await _authService.RegisterAsync(registerDto);

                if (result.Success)
                {
                    _logger.LogInformation($"User registered successfully: {registerDto.Email}");
                    return Ok(result);
                }

                _logger.LogWarning($"Registration failed for email: {registerDto.Email}. Reason: {result.Message}");
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during user registration");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Login user
        /// </summary>
        /// <param name="loginDto">User login credentials</param>
        /// <returns>JWT token and user information</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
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

                var result = await _authService.LoginAsync(loginDto);

                if (result.Success)
                {
                    _logger.LogInformation($"User logged in successfully: {loginDto.Email}");
                    return Ok(result);
                }

                _logger.LogWarning($"Login attempt failed for email: {loginDto.Email}");
                return Unauthorized(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during user login");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get current user profile
        /// </summary>
        /// <returns>Current user profile information</returns>
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (userId == 0)
                {
                    return Unauthorized(new { success = false, message = "Invalid user token" });
                }

                var result = await _authService.GetUserByIdAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user profile");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Update current user profile
        /// </summary>
        /// <param name="updateProfileDto">Updated profile information</param>
        /// <returns>Updated user profile</returns>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateProfileDto)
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

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (userId == 0)
                {
                    return Unauthorized(new { success = false, message = "Invalid user token" });
                }

                var result = await _authService.UpdateProfileAsync(userId, updateProfileDto);
                _logger.LogInformation($"Profile updated successfully for user ID: {userId}");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        /// <summary>
        /// Change user password
        /// </summary>
        /// <param name="changePasswordDto">Current and new password</param>
        /// <returns>Success confirmation</returns>
        [HttpPost("change-password")]
        [Authorize]
        //public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Invalid input data",
        //                errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
        //            });
        //        }

        //        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        //        if (userId == 0)
        //        {
        //            return Unauthorized(new { success = false, message = "Invalid user token" });
        //        }

        //        var result = await _authService.ChangePasswordAsync(userId, changePasswordDto);

        //        if (result.Success)
        //        {
        //            _logger.LogInformation($"Password changed successfully for user ID: {userId}");
        //            return Ok(result);
        //        }

        //        return result.Message == "User not found" ? NotFound(result) : BadRequest(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error changing user password");
        //        return StatusCode(500, new { success = false, message = "Internal server error" });
        //    }
        //}

        /// <summary>
        /// Verify JWT token validity
        /// </summary>
        /// <param name="token">JWT token to verify</param>
        /// <returns>Token validity status</returns>
        //[HttpPost("verify-token")]
        //public IActionResult VerifyToken([FromBody] string token)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(token))
        //        {
        //            return BadRequest(new { success = false, message = "Token is required" });
        //        }

        //        var isValid = _authService.VerifyToken(token);
        //        return Ok(new { success = true, isValid = isValid, message = isValid ? "Token is valid" : "Token is invalid" });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error verifying token");
        //        return StatusCode(500, new { success = false, message = "Internal server error" });
        //    }
        //}

        /// <summary>
        /// Logout user (client-side token removal)
        /// </summary>
        /// <returns>Logout confirmation</returns>
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            try
            {
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation($"User logged out: {userEmail}");

                return Ok(new
                {
                    success = true,
                    message = "Logged out successfully. Please remove the token from client storage."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }
    }
}
