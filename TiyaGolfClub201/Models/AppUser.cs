using Microsoft.AspNetCore.Identity;

namespace TiyaGolfClub201.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}
