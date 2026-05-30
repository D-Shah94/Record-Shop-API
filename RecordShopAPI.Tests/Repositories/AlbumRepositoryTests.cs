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

        [Test]
        public async Task UpdateAlbumAsync_WhenAlbumExists_UpdatesAndReturnsAlbum()
        {
            using var context = CreateContext();
            var album = new Album { Title = "Original Title", Artist = "Artist", Genre = "Rock", ReleaseYear = 2000, Stock = 5 };
            context.Albums.Add(album);
            await context.SaveChangesAsync();
            var repo = new AlbumRepository(context);

            var update = new Album { Title = "Updated Title", Artist = "Artist", Genre = "Rock", ReleaseYear = 2000, Stock = 10 };
            var result = await repo.UpdateAlbumAsync(album.Id, update);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Updated Title"));
            Assert.That(result.Stock, Is.EqualTo(10));
        }

        [Test]
        public async Task UpdateAlbumAsync_WhenAlbumDoesNotExist_ReturnsNull()
        {
            using var context = CreateContext();
            var repo = new AlbumRepository(context);
            var update = new Album { Title = "Ghost Album", Artist = "Nobody", Genre = "Pop", ReleaseYear = 2000 };

            var result = await repo.UpdateAlbumAsync(999, update);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task DeleteAlbumAsync_WhenAlbumExists_RemovesAndReturnsTrue()
        {
            using var context = CreateContext();
            var album = new Album { Title = "To Be Deleted", Artist = "Artist", Genre = "Rock", ReleaseYear = 2000, Stock = 1 };
            context.Albums.Add(album);
            await context.SaveChangesAsync();
            var repo = new AlbumRepository(context);

            var result = await repo.DeleteAlbumAsync(album.Id);

            Assert.That(result, Is.True);
            var found = await context.Albums.FindAsync(album.Id);
            Assert.That(found, Is.Null);
        }

        [Test]
        public async Task DeleteAlbumAsync_WhenAlbumDoesNotExist_ReturnsFalse()
        {
            using var context = CreateContext();
            var repo = new AlbumRepository(context);

            var result = await repo.DeleteAlbumAsync(999);

            Assert.That(result, Is.False);
        }
    }
}
