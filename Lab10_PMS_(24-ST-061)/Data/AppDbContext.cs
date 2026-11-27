using Lab10_PMS__24_ST_061_.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab10_PMS__24_ST_061_.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
