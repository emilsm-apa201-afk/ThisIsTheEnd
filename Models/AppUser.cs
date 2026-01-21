using Microsoft.AspNetCore.Identity;

namespace NewEvent.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
