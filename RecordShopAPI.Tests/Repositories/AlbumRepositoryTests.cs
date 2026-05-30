using Microsoft.EntityFrameworkCore;
using RecordShopAPI.App.Data;
using RecordShopAPI.App.Models;
using RecordShopAPI.App.Repositories;

namespace RecordShopAPI.Tests.Repositories
{
    [TestFixture]
    public class AlbumRepositoryTests
    {
        private RecordShopDbContext CreateContext()
        {
            // Each test gets a brand new, isolated in-memory database
            var options = new DbContextOptionsBuilder<RecordShopDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new RecordShopDbContext(options);
        }

        [Test]
        public async Task GetAllAlbumsAsync_WhenAlbumsExist_ReturnAllAlbums()
        {
            // Arrange
            using var context = CreateContext();
            context.Albums.AddRange(
                new Album { Title = "Rumours", Artist = "Fleetwood Mac", Genre = "Rock", ReleaseYear = 1977, Stock = 5 },
                new Album { Title = "Back in Black", Artist = "AC/DC", Genre = "Rock", ReleaseYear = 1980, Stock = 3 }
                );

            await context.SaveChangesAsync();
            var repo = new AlbumRepository(context);

            // Act
            var result = await repo.GetAllAlbumsAsync();

            // Assert
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllAlbumsAsync_WhenNoAlbumsExist_ReturnsEmptyList()
        {
            // Arrange
            using var context = CreateContext();
            var repo = new AlbumRepository(context);

            // Act
            var result = await repo.GetAllAlbumsAsync();

            // Assert
            Assert.That(result, Is.Empty);


        }

    }
}
