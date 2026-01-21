using Microsoft.AspNetCore.Identity;

namespace web2351_22300713.AppData
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
    }
}
