using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Otlobli.Infrastructure.MessagingModel;
using System;
using System.Data.Entity.Migrations;
using System.Linq;

namespace Otlobli.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            ContextKey = "Otlobli.Infrastructure.MessagingModel.ApplicationDbContext";
        }

        protected override void Seed(ApplicationDbContext context)
        {
            //  This method will be called after migrating to the latest version.
            if (!context.Roles.Any(r => r.Name == "Admin"))
            {
                var store = new RoleStore<Role,Guid,UserRole>(context);
                var manager = new RoleManager<Role,Guid>(store);
                var role = new Role { Name = "Admin" };
                manager.Create(role);
            }

            if (!context.Users.Any(u => u.UserName == "OtlobliAdmin"))
            {
                var store = new UserStore<User,Role,Guid,Login,UserRole,Claim>(context);
                var manager = new UserManager<User,Guid>(store);
                var user = new User()
                {
                    Email = "admin@otlobli.com",
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "Admin",
                    UserName = "OtlobliAdmin",
                    JoinDate = DateTime.Now.Date,
                    //PasswordHash = new PasswordHasher().HashPassword("REDACTED"),
                };

                manager.Create(user, "REDACTED");
                manager.AddToRole(user.Id, "Admin");
            }
        }
    }
}
