using Microsoft.EntityFrameworkCore;
using MoviesApi.Models;

namespace MoviesApi.Data
{
    public class MoviesApiContext : DbContext
    {
        public MoviesApiContext(DbContextOptions<MoviesApiContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; } = null!;

        public DbSet<Rental> Rentals { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>()
                .Property(m => m.Rating)
                .HasPrecision(3, 1);

            modelBuilder.Entity<Movie>().Property(m => m.IsAvailable)
                .HasDefaultValue(true).HasSentinel(false).IsConcurrencyToken();
            modelBuilder.Entity<Rental>().Property(r => r.ReturnedAt).IsConcurrencyToken();
            modelBuilder.Entity<Rental>().Property(r => r.Customer).HasMaxLength(120);
            modelBuilder.Entity<Rental>().HasOne(r => r.Movie).WithMany(m => m.Rentals)
                .HasForeignKey(r => r.MovieId).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Rental>().HasIndex(r => r.MovieId).IsUnique()
                .HasFilter("[ReturnedAt] IS NULL");

        }
    }
}
