using System.Data.Entity;
using Otlobli.DataAccess.Migrations;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class OtlobliContext : DbContext
    {
        public OtlobliContext() : base("OtlobliConnectionString")
        {
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<OtlobliContext, Configuration>());
        }

        public DbSet<Resturant> Resturants { get; set; }

    }
}
