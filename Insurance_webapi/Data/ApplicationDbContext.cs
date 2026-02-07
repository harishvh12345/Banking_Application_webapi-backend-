using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Diagnostics;

using Insurance_webapi.Models;

namespace Insurance_webapi.Data

{

    public class ApplicationDbContext : DbContext

    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<PolicyModel> policymodel { get; set; }

        public DbSet<ClaimModel> claimmodel { get; set; }

        public DbSet<PropertyDetails> PropertyDetails { get; set; }

        public DbSet<VehicleDetails> VehicleDetails { get; set; }

        // 👇 Suppress EF Core PendingModelChangesWarning

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

            optionsBuilder.ConfigureWarnings(w =>

                w.Ignore(RelationalEventId.PendingModelChangesWarning));

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            // Configure PolicyModel

            modelBuilder.Entity<PolicyModel>()

                .HasKey(p => p.Id);

            modelBuilder.Entity<PolicyModel>()

                .Property(p => p.PolicyType)

                .HasConversion<string>(); // Store enum as string

            modelBuilder.Entity<PolicyModel>()

                .Property(p => p.Status)

                .HasDefaultValue("Pending"); // Default status

            modelBuilder.Entity<PolicyModel>()

                .HasOne(p => p.User)

                .WithMany(u => u.Policies)

                .HasForeignKey(p => p.UserId)

                .OnDelete(DeleteBehavior.Cascade);

            // Configure ClaimModel

            modelBuilder.Entity<ClaimModel>()

                .HasKey(c => c.Id);

            modelBuilder.Entity<ClaimModel>()

                .HasOne(c => c.Policy)

                .WithMany(p => p.Claims)

                .HasForeignKey(c => c.PolicyId)

                .OnDelete(DeleteBehavior.Cascade);

            // Configure User

            modelBuilder.Entity<User>()

                .HasKey(u => u.Id);

            modelBuilder.Entity<User>()

                .Property(u => u.Role)

                .HasConversion<string>();

            modelBuilder.Entity<User>()

                .Property(u => u.Pincode)

                .HasPrecision(6, 0);

            base.OnModelCreating(modelBuilder);

            // Configure Policy ↔ PropertyDetails

            modelBuilder.Entity<PolicyModel>()

                .HasOne(p => p.PropertyDetails)

                .WithOne(pd => pd.Policy)

                .HasForeignKey<PropertyDetails>(pd => pd.PolicyId)

                .OnDelete(DeleteBehavior.Restrict);

            // Configure Policy ↔ VehicleDetails

            modelBuilder.Entity<PolicyModel>()

                .HasOne(p => p.VehicleDetails)

                .WithOne(vd => vd.Policy)

                .HasForeignKey<VehicleDetails>(vd => vd.PolicyId)

                .OnDelete(DeleteBehavior.Restrict);

            // 👇 Seed admin user with bcrypt hash generated at runtime

            modelBuilder.Entity<User>().HasData(

                new User

                {

                    Id = 1,

                    FirstName = "Admin",

                    LastName = "User",

                    Email = "admin@xycinsurance.com",

                    PhoneNumber = "7767675679",

                    Role = Role.Admin,

                    Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"),

                    Address = "Poonamallee",

                    Pincode = 600056,

                    City = "Chennai"

                }

            );

        }

    }

}
