using HomeSimulation1.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace HomeSimulation1.Models
{
    public class AppUser :IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}
