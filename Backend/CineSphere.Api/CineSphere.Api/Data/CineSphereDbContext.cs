using CineSphere.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CineSphere.Api.Data
{
    public class CineSphereDbContext : DbContext
    {
        public CineSphereDbContext(DbContextOptions<CineSphereDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<ReviewComment> ReviewComments { get; set; }

        public DbSet<Follow> Follows { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<Watchlist> Watchlists { get; set; }
    }
}