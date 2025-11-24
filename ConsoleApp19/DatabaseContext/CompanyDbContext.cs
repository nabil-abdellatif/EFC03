using ConsoleApp19.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.DatabaseContext
{
    public class CompanyDbContext : DbContext
    {
        // DbSet properties
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Flight> Flights { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirlineG01;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Airline Configuration
            modelBuilder.Entity<Airline>(entity =>
            {
                entity.HasKey(a => a.AirlineId);
                entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(a => a.Name).IsUnique();
            });

            // Phone Configuration
            modelBuilder.Entity<Phone>(entity =>
            {
                entity.HasKey(p => p.PhoneId);
                entity.Property(p => p.PhoneNumber).IsRequired().HasMaxLength(20);

                entity.HasOne(p => p.Airline)
                      .WithMany(a => a.Phones)
                      .HasForeignKey(p => p.AirlineId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Aircraft Configuration
            modelBuilder.Entity<Aircraft>(entity =>
            {
                entity.HasKey(a => a.AircraftId);
                entity.Property(a => a.Model).IsRequired().HasMaxLength(50);

                entity.HasOne(a => a.Airline)
                      .WithMany(al => al.Aircrafts)
                      .HasForeignKey(a => a.AirlineId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Employee Configuration
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

                entity.HasOne(e => e.Airline)
                      .WithMany(a => a.Employees)
                      .HasForeignKey(e => e.AirlineId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Transaction Configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.TransactionId);
                entity.Property(t => t.Amount).HasColumnType("decimal(12,2)");

                entity.HasOne(t => t.Airline)
                      .WithMany(a => a.Transactions)
                      .HasForeignKey(t => t.AirlineId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Route Configuration
            modelBuilder.Entity<Route>(entity =>
            {
                entity.HasKey(r => r.RouteId);
                entity.Property(r => r.FromCity).IsRequired().HasMaxLength(100);
                entity.Property(r => r.ToCity).IsRequired().HasMaxLength(100);
            });

            // Flight Configuration
            modelBuilder.Entity<Flight>(entity =>
            {
                entity.HasKey(f => f.FlightId);
                entity.Property(f => f.Duration).HasColumnType("decimal(4,2)");
                entity.Property(f => f.Price).HasColumnType("decimal(8,2)");

                entity.HasOne(f => f.Route)
                      .WithMany(r => r.Flights)
                      .HasForeignKey(f => f.RouteId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Aircraft)
                      .WithMany(a => a.Flights)
                      .HasForeignKey(f => f.AircraftId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}