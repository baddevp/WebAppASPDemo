using Microsoft.EntityFrameworkCore;

namespace WebAppDemo.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<MonHoc> MonHocs { get; set; }

    }
}
