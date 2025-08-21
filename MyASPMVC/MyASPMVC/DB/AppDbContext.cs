using Microsoft.EntityFrameworkCore;
using MyASPMVC.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MyASPMVC.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // 你可以在這裡配置模型規則
        }

        
        public DbSet<Role> Roles { set; get; }
        public DbSet<Profession> Professions { set; get; }
        public DbSet<Gender> Genders { set; get; }
        
    }
}
