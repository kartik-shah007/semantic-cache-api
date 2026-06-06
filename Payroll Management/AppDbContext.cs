using Microsoft.EntityFrameworkCore;
using Payroll_Management.Models;
using System.Collections.Generic;

namespace Payroll_Management
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<CacheAnalyticsLog> CacheAnalyticsLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Ensure API keys are unique and quickly searchable
            modelBuilder.Entity<Tenant>()
                .HasIndex(t => t.ApiKey)
                .IsUnique();
        }
    }
}
