using Microsoft.AspNetCore.Identity;

namespace Dashboard.DAL
{
    public class ApplicationUser :IdentityUser
    {
        public  string FName { get; set; }
        public string LName { get; set; }

    }
}
