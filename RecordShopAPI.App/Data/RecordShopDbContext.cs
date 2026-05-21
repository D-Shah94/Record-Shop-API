using Microsoft.EntityFrameworkCore;
using RecordShopAPI.App.Models;

namespace RecordShopAPI.App.Data
{
    public class RecordShopDbContext : DbContext
    {
        public RecordShopDbContext(DbContextOptions<RecordShopDbContext> options) : base(options)
        {

        }

        public DbSet<Album> Albums { get; set; }

    }
}
