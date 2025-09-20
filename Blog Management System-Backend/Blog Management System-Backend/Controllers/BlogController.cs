using Blog_Management_System_Backend.DTOs;
using Blog_Management_System_Backend.Models;
using Blog_Management_System_Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog_Management_System_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;
        private readonly ILogger<BlogController> _logger;

        public BlogController(IBlogService blogService, ILogger<BlogController> logger)
        {
            _blogService = blogService;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllBlogs([FromQuery] int page = 1) // Added default value for 'page'
        {
            var blogs = await _blogService.GetAllBlogsAsync(page); // Pass 'page' parameter to the service method
            return Ok(blogs);
        }

        /// <summary>
        /// Get blog by ID and increment view count
        /// </summary>
        /// <param name="id">Blog ID</param>
        /// <returns>Blog details</returns>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBlogById(int id)
        {
            var blog = await _blogService.GetBlogByIdAsync(id);
            return Ok(blog);
        }

        /// <summary>
        /// Create a new blog post
        /// </summary>
        /// <param name="createBlogDto">Blog creation data</param>
        /// <returns>Created blog details</returns>
        [HttpPost]
        public async Task<IActionResult> CreateBlog([FromBody] CreateBlogDto createBlogDto)
        {
            var blog = await _blogService.CreateBlogAsync(createBlogDto);
            return CreatedAtAction(nameof(GetBlogById), new { id = blog.Id }, blog);
        }

        /// <summary>
        /// Update an existing blog post
        /// </summary>
        /// <param name="id">Blog ID to update</param>
        /// <param name="updateBlogDto">Updated blog data</param>
        /// <returns>Updated blog details</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBlog(int id, [FromBody] UpdateBlogDto updateBlogDto)
        {
            var updated = await _blogService.UpdateBlogAsync(id, updateBlogDto);
            return Ok(updated);
        }

        /// <summary>
        /// Delete a blog post
        /// </summary>
        /// <param name="id">Blog ID to delete</param>
        /// <returns>Deletion confirmation</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            await _blogService.DeleteBlogAsync(id);
            return NoContent();
        }

        // Removed extended endpoints to match IBlogService

        // Removed extended endpoints to match IBlogService

        // Removed extended endpoints to match IBlogService

        // Removed extended endpoints to match IBlogService
    }
}
