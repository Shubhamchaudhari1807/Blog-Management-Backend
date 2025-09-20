using Blog_Management_System_Backend.DTOs;

namespace Blog_Management_System_Backend.Services
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogDto>> GetAllBlogsAsync(int page);
        Task<BlogDto> GetBlogByIdAsync(int id);
        Task<BlogDto> CreateBlogAsync(CreateBlogDto createBlogDto);
        Task<BlogDto> UpdateBlogAsync(int id, UpdateBlogDto updateBlogDto);
        Task DeleteBlogAsync(int id);
    }
}
