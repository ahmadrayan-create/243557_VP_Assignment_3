using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _243557_VP_Assignment_3.Models;

namespace _243557_VP_Assignment_3.Data
{
    // Inherit from IdentityDbContext to use built-in login tables
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // My custom tables for the Leave Management System
        public DbSet<EmployeeModel> Employees { get; set; }
        public DbSet<LeaveModel> LeaveRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // TechNova Requirement: Email and CNIC must be unique
            builder.Entity<EmployeeModel>().HasIndex(e => e.Email).IsUnique();
            builder.Entity<EmployeeModel>().HasIndex(e => e.CNIC).IsUnique();
        }
    }
}