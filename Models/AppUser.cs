using Microsoft.AspNetCore.Identity;

namespace Simulation_4.Models
{
    public class AppUser:IdentityUser
    {
        public string Name {  get; set; }
        public string Surname { get; set; }
    }
}
