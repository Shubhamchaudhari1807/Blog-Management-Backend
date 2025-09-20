using Blog_Management_System_Backend.Data;
using Blog_Management_System_Backend.DTOs;
using Blog_Management_System_Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Blog_Management_System_Backend.Services
{
    public class BlogService : IBlogService
    {
        private readonly ApplicationDbContext _context;

        public BlogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BlogDto>> GetAllBlogsAsync(int page)
        {
            const int pageSize = 10; // Define a page size
            return await _context.Blogs
                .Include(b => b.Author)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BlogDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Content = b.Content,
                    Category = b.Category,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author.Name,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<BlogDto> GetBlogByIdAsync(int id)
        {
            var blog = await _context.Blogs
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (blog == null)
            {
                throw new KeyNotFoundException("Blog not found");
            }

            return new BlogDto
            {
                Id = blog.Id,
                Title = blog.Title,
                Content = blog.Content,
                Category = blog.Category,
                AuthorId = blog.AuthorId,
                AuthorName = blog.Author.Name,
                CreatedAt = blog.CreatedAt,
                UpdatedAt = blog.UpdatedAt
            };
        }

        public async Task<BlogDto> CreateBlogAsync(CreateBlogDto createBlogDto)
        {
            // Verify author exists
            var authorExists = await _context.Users.AnyAsync(u => u.Id == createBlogDto.AuthorId);
            if (!authorExists)
            {
                throw new KeyNotFoundException("Author not found");
            }

            var blog = new Blog
            {
                Title = createBlogDto.Title,
                Content = createBlogDto.Content,
                Category = createBlogDto.Category,
                AuthorId = createBlogDto.AuthorId
            };

            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            return await GetBlogByIdAsync(blog.Id);
        }

        public async Task<BlogDto> UpdateBlogAsync(int id, UpdateBlogDto updateBlogDto)
        {
            var blog = await _context.Blogs.FindAsync(id);
            if (blog == null)
            {
                throw new KeyNotFoundException("Blog not found");
            }

            blog.Title = updateBlogDto.Title;
            blog.Content = updateBlogDto.Content;
            blog.Category = updateBlogDto.Category;
            blog.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return await GetBlogByIdAsync(id);
        }

        public async Task DeleteBlogAsync(int id)
        {
            var blog = await _context.Blogs.FindAsync(id);
            if (blog == null)
            {
                throw new KeyNotFoundException("Blog not found");
            }

            _context.Blogs.Remove(blog);
            await _context.SaveChangesAsync();
        }
    }
}
