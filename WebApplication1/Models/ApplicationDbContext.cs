using Microsoft.EntityFrameworkCore;

namespace VertoWebApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<HomeContent> HomeContents { get; set; }
    }
}

