using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QUANLYDULICH.Models;

namespace QUANLYDULICH.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<DatTour> DatTour { get; set; }
        public DbSet<Tour> Tours { get; set; }

        public DbSet<TourImage> TourImages { get; set; }
        public DbSet<TourSchedule> TourSchedule { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tour>().ToTable("Tour");
        }
    }
}