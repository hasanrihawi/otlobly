using System;
using System.Data.Entity.Migrations;
using System.Data.Entity.Validation;
using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Otlobli.Model;

namespace Otlobli.DataAccess.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            //ContextKey = "Otlobli.Infrastructure.MessagingModel.ApplicationDbContext";
        }

        protected override void Seed(ApplicationDbContext context)
        {
            try
            {
                //  This method will be called after migrating to the latest version.
                if (!context.Roles.Any(r => r.Name == RolesNames.WebsiteAdmin))
                {
                    var store = new RoleStore<Role, Guid, UserRole>(context);
                    var manager = new RoleManager<Role, Guid>(store);
                    manager.Create(new Role { Name = RolesNames.WebsiteAdmin, NameArabic = "ÇáãÏíÑ ÇáÚÇã ááãæÞÚ" });
                    manager.Create(new Role { Name = RolesNames.WebsiteManager, NameArabic = "ãÔÑÝ ááãæÞÚ" });
                    manager.Create(new Role { Name = RolesNames.RestaurantAdmin, NameArabic = "ÇáãÏíÑ ÇáÚÇã ááãØÚã" });
                    manager.Create(new Role { Name = RolesNames.RestaurantManager, NameArabic = "ãÔÑÝ ááãØÚã" });
                    manager.Create(new Role { Name = RolesNames.User, NameArabic = "ãÓÊÎÏã ÚÇÏí" });
                }

                if (!context.Users.Any(u => u.UserName == "OtlobliAdmin"))
                {
                    var store = new UserStore<User, Role, Guid, Login, UserRole, Claim>(context);
                    var manager = new UserManager<User, Guid>(store);
                    var user = new User()
                    {
                        Email = "admin@otlobli.com",
                        EmailConfirmed = true,
                        FirstName = RolesNames.WebsiteAdmin,
                        LastName = RolesNames.WebsiteAdmin,
                        UserName = "OtlobliAdmin",
                        CreatedDateTime = DateTime.Now.Date,
                        Country = "a",
                        City = "a",
                        Region = "a",
                        FullAddress = "a",

                        //PasswordHash = new PasswordHasher().HashPassword("REDACTED"),
                    };

                    manager.Create(user, "REDACTED");
                    manager.AddToRole(user.Id, RolesNames.WebsiteAdmin);
                }
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    var x = String.Format(
                        "Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        string xx = String.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName,
                            ve.ErrorMessage);
                    }
                }
                throw;
            }
        }
    }
}
