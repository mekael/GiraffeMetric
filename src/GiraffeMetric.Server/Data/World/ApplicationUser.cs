using Microsoft.AspNetCore.Identity;

namespace GiraffeMetric.Server.Data
{
    public class ApplicationUser : IdentityUser<Guid>
    {

        public string Mongoid {get;set;}
        public int TotalNumberOfDaysLoginCount { get; set; }
        public int LoginStreak { get; set; }
          public DateTimeOffset LastLoginTimestamp { get; set; }
 
    }
}