using EmployeeImport.Mvc.Data.Configurations.EmployeeApp.Core.Data.Configurations;
using EmployeeImport.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeImport.Mvc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
