using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace WebappDb
{
    // Application user identity is managed by ASP.NET Core Identity
    // (hashed passwords, security stamp). UserName is the e-mail address.
    public partial class Users : IdentityUser<int>
    {
        public Users()
        {
            UserExperiments = new HashSet<UserExperiments>();
        }

        public string Surname { get; set; } = string.Empty;

        public string Forename { get; set; } = string.Empty;

        public virtual ICollection<UserExperiments> UserExperiments { get; set; }
    }
}
