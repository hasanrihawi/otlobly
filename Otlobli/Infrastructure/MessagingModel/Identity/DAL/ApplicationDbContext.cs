using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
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

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Map Entities to their tables.
            modelBuilder.Entity<User>().ToTable("User");
            //modelBuilder.Entity<MyRole>().ToTable("Role");
            //modelBuilder.Entity<MyClaim>().ToTable("UserClaim");
            //modelBuilder.Entity<MyLogin>().ToTable("UserLogin");
            //modelBuilder.Entity<MyUserRole>().ToTable("UserRole");
        }
    }
}