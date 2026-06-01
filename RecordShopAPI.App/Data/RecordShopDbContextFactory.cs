using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RecordShopAPI.App.Data
{
    public class RecordShopDbContextFactory : IDesignTimeDbContextFactory<RecordShopDbContext>
    {
        public RecordShopDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RecordShopDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=RecordShopDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

            return new RecordShopDbContext(optionsBuilder.Options);
        }
    }
}
