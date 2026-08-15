using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;

namespace SchoolApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } // constructor to pass options to the base class constructor , options are the configuration settings for the database context, such as the connection string and other options.

        public DbSet<Student> Students { get; set; }
    }
}
