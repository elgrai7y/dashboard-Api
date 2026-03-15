using Microsoft.AspNetCore.Identity;

namespace Dashboard.DAL
{
    public class ApplicationRole : IdentityRole
    {
        public string? Desciption { get; set; }

    }
}
