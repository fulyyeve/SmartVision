using Microsoft.EntityFrameworkCore;
using SmartVision.Web.Models;

namespace SmartVision.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<DetectionLog> DetectionLogs { get; set; }  

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AppUser>(b =>
            {
                b.Property(u => u.UserID)
                    .ValueGeneratedOnAdd()
                    .HasAnnotation("Sqlite:Autoincrement", true);

                b.Property(u => u.UserMail)
                    .IsRequired()
                    .HasMaxLength(256)
                    .HasColumnType("TEXT");

                b.Property(u => u.UserName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.Property(u => u.HashedPassword)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnType("TEXT");
            });

            modelBuilder.Entity<DetectionLog>(b =>
            {
                b.Property(l => l.LogID)
                    .ValueGeneratedOnAdd()
                    .HasAnnotation("Sqlite:Autoincrement", true);

                b.Property(l => l.Label)
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property(l => l.DetectionTime)
                    .IsRequired()
                    .HasColumnType("TEXT");
                
                b.Property(l => l.Confidence)
                    .IsRequired();

                b.HasOne(l => l.DetectedBy)
                    .WithMany(u => u.Logs)
                    .HasForeignKey(l => l.DetectedByID)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

