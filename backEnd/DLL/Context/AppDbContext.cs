using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dll.Context
{
    public class AppDbContext:IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieComment> Comments { get; set; }
        public DbSet<MovieSession> Sessions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MovieComment>().HasOne(c => c.Movie).WithMany(m => m.Comments).HasForeignKey(c => c.MovieId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<MovieSession>().HasOne(c => c.Movie).WithMany(m => m.Sessions).HasForeignKey(c => c.MovieId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        }
    }
}
