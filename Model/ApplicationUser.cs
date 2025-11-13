using Microsoft.AspNetCore.Identity;

namespace ProjetBackend.Model
{
    public class ApplicationUser:IdentityUser
    {
        public string Role { get; set; }
    }
}
