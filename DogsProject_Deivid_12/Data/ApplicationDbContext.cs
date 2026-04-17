using DogsProject_Deivid_12.Models;
using Microsoft.EntityFrameworkCore;

namespace DogsProject_Deivid_12.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Dog> Dogs { get; set; }
    }
}
