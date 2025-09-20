using System.Reflection.Metadata;

namespace Blog_Management_System_Backend.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    }

    public enum UserRole
    {
        User = 0,
        Author = 1,
        Admin = 2
    }
}
