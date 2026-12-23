using Microsoft.AspNetCore.Identity;

namespace GiraffeMetric.Server.Data
{
    public class ApplicationUser : IdentityUser<Guid>
    {

        public string Mongoid {get;set;}

        
 
    }
}