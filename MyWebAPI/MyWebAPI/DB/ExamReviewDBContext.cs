using Microsoft.EntityFrameworkCore;
using MyWebAPI.Model;

namespace MyWebAPI.DB
{
    public class ExamReviewDBContext : DbContext
    {
        public ExamReviewDBContext(DbContextOptions<ExamReviewDBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // 你可以在這裡配置模型規則
        }

        public DbSet<Customer> Customers { set; get; }
        public DbSet<Order> Orders { set; get; }
        public DbSet<Product> Products { set; get; }
    }
}
