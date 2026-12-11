using Microsoft.AspNetCore.Identity;

namespace Project.Core.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName {get; set;} = string.Empty;
        public string? AvatarUrl {get; set;}
        public string? Adress {get; set;}
        public bool IsActive {get; set;} = true;
        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}