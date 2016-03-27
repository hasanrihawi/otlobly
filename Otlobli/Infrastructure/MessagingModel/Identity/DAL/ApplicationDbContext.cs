using Microsoft.AspNet.Identity.EntityFramework;

namespace Otlobli.Infrastructure.MessagingModel
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext() : base("OtlobliConnectionString")
        {
        }
        
        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}