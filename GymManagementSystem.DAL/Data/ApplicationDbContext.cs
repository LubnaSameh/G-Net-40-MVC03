using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureGymUser<Member>(builder);
        ConfigureGymUser<Trainer>(builder);

        builder.Entity<Member>(entity =>
        {
            entity.Property(x => x.JoinDate).HasDefaultValueSql("getdate()");
            entity.Property(x => x.Photo).HasMaxLength(250);
            entity.HasOne(x => x.HealthRecord)
                .WithOne(x => x.Member)
                .HasForeignKey<HealthRecord>(x => x.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Trainer>(entity =>
        {
            entity.Property(x => x.HireDate).HasDefaultValueSql("getdate()");
            entity.Property(x => x.Specialties)
                .HasConversion<string>()
                .HasMaxLength(30);
        });

        builder.Entity<HealthRecord>(entity =>
        {
            entity.Property(x => x.Height).HasPrecision(6, 2);
            entity.Property(x => x.Weight).HasPrecision(6, 2);
            entity.Property(x => x.BloodType).HasMaxLength(3).IsRequired();
            entity.Property(x => x.Note).HasMaxLength(200);
            entity.Property(x => x.LastUpdate).HasDefaultValueSql("getdate()");
        });

        builder.Entity<Plan>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Price).HasPrecision(10, 2);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.ToTable(t => t.HasCheckConstraint("CK_Plans_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));
        });

        builder.Entity<Category>(entity =>
        {
            entity.Property(x => x.CategoryName).HasMaxLength(20).IsRequired();
            entity.HasData(
                new Category { Id = 1, CategoryName = "Cardio" },
                new Category { Id = 2, CategoryName = "Strength" },
                new Category { Id = 3, CategoryName = "Yoga" },
                new Category { Id = 4, CategoryName = "Boxing" },
                new Category { Id = 5, CategoryName = "CrossFit" });
        });

        builder.Entity<Session>(entity =>
        {
            entity.Property(x => x.Description).HasMaxLength(200).IsRequired();
            entity.HasOne(x => x.Trainer)
                .WithMany(x => x.Sessions)
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Sessions)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Sessions_Capacity", "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint("CK_Sessions_DateRange", "[EndDate] > [StartDate]");
            });
        });

        builder.Entity<Booking>(entity =>
        {
            entity.Property(x => x.BookingDate).HasDefaultValueSql("getdate()");
            entity.Property(x => x.IsAttended).HasDefaultValue(false);
            entity.HasIndex(x => new { x.MemberId, x.SessionId }).IsUnique();
            entity.HasOne(x => x.Member)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Session)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Membership>(entity =>
        {
            entity.Property(x => x.StartDate).HasDefaultValueSql("getdate()");
            entity.HasOne(x => x.Member)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Plan)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => x.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureGymUser<T>(ModelBuilder builder)
        where T : GymUser
    {
        builder.Entity<T>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(11).IsRequired();
            entity.Property(x => x.Gender).HasConversion<string>().HasMaxLength(10);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.Phone).IsUnique();
            entity.OwnsOne(x => x.Address, address =>
            {
                address.Property(x => x.BuildingNumber)
                    .HasColumnName("BuildingNumber")
                    .HasMaxLength(10)
                    .IsRequired();
                address.Property(x => x.Street)
                    .HasColumnName("Street")
                    .HasMaxLength(30)
                    .IsRequired();
                address.Property(x => x.City)
                    .HasColumnName("City")
                    .HasMaxLength(30)
                    .IsRequired();
            });
            entity.ToTable(t =>
            {
                t.HasCheckConstraint($"CK_{typeof(T).Name}_Email_Format", "[Email] LIKE '%_@_%._%'");
                t.HasCheckConstraint($"CK_{typeof(T).Name}_Phone_Format", "([Phone] LIKE '010[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR [Phone] LIKE '011[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR [Phone] LIKE '012[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR [Phone] LIKE '015[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')");
            });
        });
    }
}
