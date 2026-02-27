using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Policies> Policies { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<AttendanceRecords> AttendanceRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Policy
            modelBuilder.Entity<Policies>(entity =>
            {
                // Indexes
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.IsDeleted);
            });

            // Employee
            modelBuilder.Entity<Employees>(entity =>
            {
                // Relationship
                entity.HasOne(e => e.Policy)
                    .WithMany(p => p.Employees)
                    .HasForeignKey(e => e.PolicyId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Indexes
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => new { e.PolicyId, e.IsDeleted });
                entity.HasIndex(e => e.IsDeleted);
            });

            // AttendanceRecord
            modelBuilder.Entity<AttendanceRecords>(entity =>
            {
                // Relationship
                entity.HasOne(e => e.Employee)
                    .WithMany(emp => emp.AttendanceRecords)
                    .HasForeignKey(e => e.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                // For one attendance per employee per date
                entity.HasIndex(e => new { e.EmployeeId, e.AttendanceDate }).IsUnique();

                // Indexes
                entity.HasIndex(e => new { e.EmployeeId, e.IsDeleted });
                entity.HasIndex(e => new { e.AttendanceDate, e.IsDeleted });
                entity.HasIndex(e => e.IsDeleted);
            });
        }

    }
}
