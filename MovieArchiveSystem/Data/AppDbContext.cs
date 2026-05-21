using Microsoft.EntityFrameworkCore;
using MovieArchiveSystem.Models;
using System.Collections.Generic;

namespace MovieArchiveSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
    }
}