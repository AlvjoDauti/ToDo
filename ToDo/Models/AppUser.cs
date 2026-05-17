using Microsoft.AspNetCore.Identity;

namespace ToDo.Models
{
    public class AppUser: IdentityUser
    {

        public string Name { get; set; }  
    }
}
