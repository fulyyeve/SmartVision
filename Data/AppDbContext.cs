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
    }
}

