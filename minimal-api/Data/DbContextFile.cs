using Microsoft.EntityFrameworkCore;
using minimal_api.Model;

namespace minimal_api.Data
{
    public class DbContextFile : DbContext
    {
        public DbContextFile(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
