using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PhotoBooths.Enum;
using PhotoBooths.Models;
using System.Text.Json;

namespace PhotoBooths.Repository
{
    public class RepositoryDbContext : DbContext
    {
        public DbSet<Booking> Bookings { get; set; }

        public DbSet<BoothReview> Reviews { get; set; }

        public DbSet<Location> Locations { get; set; }

        public DbSet<PhotoBooth> PhotoBooths { get; set; }

        public DbSet<User> Users { get; set; }

        public RepositoryDbContext(DbContextOptions<RepositoryDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Location>()
                .HasMany(e => e.Booths)
                .WithOne(e => e.Location)
                .HasForeignKey("location_id");
            modelBuilder.Entity<Booking>()
                .HasOne(e => e.Booth)
                .WithMany(e => e.Bookings)
                .HasForeignKey("booth_id");
            modelBuilder.Entity<Booking>()
                .HasOne(e => e.User)
                .WithMany(e => e.Bookings)
                .HasForeignKey("user_id");
            modelBuilder.Entity<BoothReview>()
                .HasOne(e => e.Booth)
                .WithMany(e => e.Reviews)
                .HasForeignKey("booth_id");
            modelBuilder.Entity<BoothReview>()
                .HasOne(e => e.User)
                .WithMany(e => e.Reviews)
                .HasForeignKey("user_id");

            modelBuilder.Entity<User>()
                .Property(p => p.Roles)
                .HasConversion(roleConverter, roleComparer);
            modelBuilder.Entity<PhotoBooth>()
                .Property(p => p.Type)
                .HasConversion<string>();
            modelBuilder.Entity<PhotoBooth>()
                .Property(p => p.AvailabilityStatus)
                .HasConversion<string>();
            modelBuilder.Entity<Booking>()
                .Property(p => p.Status)
                .HasConversion<string>();
        }

        private readonly ValueConverter<List<RoleName>, string> roleConverter = new(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<RoleName>>(v, (JsonSerializerOptions?)null) ?? new List<RoleName>()
        );

        private readonly ValueComparer<List<RoleName>> roleComparer = new(
            (c1, c2) => c1!.SequenceEqual(c2!),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList()
        );
    }
}
