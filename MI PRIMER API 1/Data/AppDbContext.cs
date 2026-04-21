using MI_PRIMER_API_1.Models;
using Microsoft.EntityFrameworkCore;

namespace MI_PRIMER_API_1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
        base(options)
        { }
        public DbSet<Product> Products { get; set; }
    }

}
