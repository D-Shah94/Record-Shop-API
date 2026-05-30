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

        [Test]
        public async Task GetAlbumByIdAsync_WhenAlbumExists_ReturnsAlbum()
        {
            // Arrange
            using var context = CreateContext();
            var album = new Album { Title = "Kind of Blue", Artist = "Miles Davis", Genre = "Jazz", ReleaseYear = 1959, Stock = 2 };
            context.Albums.Add(album);
            await context.SaveChangesAsync();
            var repo = new AlbumRepository(context);

            // Act
            var result = await repo.GetAlbumByIdAsync(album.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Kind of Blue"));
        }

        [Test]
        public async Task GetAlbumByIdAsync_WhenAlbumDoesNotExist_ReturnsNull()
        {
            // Arrange
            using var context = CreateContext();
            var repo = new AlbumRepository(context);

            // Act
            var result = await repo.GetAlbumByIdAsync(999);

            // Assert
            Assert.That(result, Is.Null);
        }

    }
}
