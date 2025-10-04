using CRUD_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CRUD_API.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EmpDetails> EmpDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Explicitly map entity to table name in the database
            modelBuilder.Entity<EmpDetails>().ToTable("EmpDetails");
        }
    }

}
