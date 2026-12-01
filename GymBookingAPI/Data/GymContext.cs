using GymBookingAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymBookingAPI.Data;

// IdentityDbContext adds the user, role and login tables to our database
public class GymContext(DbContextOptions<GymContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<GymClass> GymClasses => Set<GymClass>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // must be first - configures the Identity tables

        // Trainer 1 -> many GymClasses. Restrict = can't delete a trainer who still has classes (UC1)
        modelBuilder.Entity<GymClass>()
            .HasOne(c => c.Trainer)
            .WithMany(t => t.Classes)
            .HasForeignKey(c => c.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Deleting a class or member removes their bookings
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.GymClass)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.GymClassId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Member)
            .WithMany(m => m.Bookings)
            .HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        // Business rules enforced by the database too
        modelBuilder.Entity<Trainer>().HasIndex(t => t.Email).IsUnique();
        modelBuilder.Entity<Member>().HasIndex(m => m.Email).IsUnique();
        modelBuilder.Entity<Booking>().HasIndex(b => new { b.MemberId, b.GymClassId }).IsUnique(); // no double-booking

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trainer>().HasData(
            new Trainer { Id = 1, Name = "Aoife Byrne", Email = "aoife@gym.ie", Speciality = "HIIT" },
            new Trainer { Id = 2, Name = "Ciaran Walsh", Email = "ciaran@gym.ie", Speciality = "Yoga" });

        modelBuilder.Entity<GymClass>().HasData(
            new GymClass { Id = 1, Title = "Morning HIIT", StartTime = new DateTime(2026, 12, 7, 7, 0, 0), Capacity = 12, TrainerId = 1 },
            new GymClass { Id = 2, Title = "Lunchtime Yoga", StartTime = new DateTime(2026, 12, 7, 13, 0, 0), Capacity = 15, TrainerId = 2 },
            new GymClass { Id = 3, Title = "Evening Circuits", StartTime = new DateTime(2026, 12, 8, 18, 30, 0), Capacity = 2, TrainerId = 1 });

        modelBuilder.Entity<Member>().HasData(
            new Member { Id = 1, Name = "Sean Murphy", Email = "sean@example.com", JoinDate = new DateTime(2026, 9, 1) },
            new Member { Id = 2, Name = "Niamh Kelly", Email = "niamh@example.com", JoinDate = new DateTime(2026, 10, 15) });

        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, MemberId = 1, GymClassId = 1, BookedAt = new DateTime(2026, 11, 20, 9, 0, 0) },
            new Booking { Id = 2, MemberId = 2, GymClassId = 3, BookedAt = new DateTime(2026, 11, 21, 10, 0, 0) });
    }
}