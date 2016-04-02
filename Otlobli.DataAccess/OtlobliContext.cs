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

        public DbSet<Coupons> Coupons { get; set; }
        public DbSet<Devices> Devices { get; set; }
        public DbSet<Images> Images { get; set; }
        public DbSet<Meals> Meals { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Restaurants> Resturants { get; set; }
        public DbSet<Settings> Settings { get; set; }

    }
}
