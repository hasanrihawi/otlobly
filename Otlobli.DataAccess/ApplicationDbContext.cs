using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;
using Otlobli.DataAccess.Migrations;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class ApplicationDbContext : IdentityDbContext<User, Role, Guid, Login, UserRole, Claim>
    {
        public ApplicationDbContext() : base("OtlobliConnectionString")
        {
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<ApplicationDbContext, Configuration>());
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
            modelBuilder.Entity<Role>().ToTable("Role");
            modelBuilder.Entity<Claim>().ToTable("UserClaim");
            modelBuilder.Entity<Login>().ToTable("UserLogin");
            modelBuilder.Entity<UserRole>().ToTable("UserRole");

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