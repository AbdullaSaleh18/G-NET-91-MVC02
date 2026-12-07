using Assignment2_mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment2_mvc.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options)
            : base(options)
        {
        }

        public DbSet<Plan> Plans { get; set; }
    }
}