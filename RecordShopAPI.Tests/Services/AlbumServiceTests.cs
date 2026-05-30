using Moq;
using RecordShopAPI.App.Models;
using RecordShopAPI.App.Repositories;
using RecordShopAPI.App.Services;


namespace RecordShopAPI.Tests.Services
{
    [TestFixture]
    public class AlbumServiceTests
    {
        private Mock<IAlbumRepository> _mockRepo = null!;
        private AlbumService _service = null!;

        [SetUp]
        public void SetUp()
        {
            // Runs before each [Test] method
            _mockRepo = new Mock<IAlbumRepository>();
            _service = new AlbumService(_mockRepo.Object);
        }

        [Test]
        public async Task GetAllAlbumsAsync_ReturnsSameListFromRepository()
        {
            // Arrange - tell Moq what to return when GetAllAlbumsAsync is called
            var fakeAlbums = new List<Album>
            {
                new Album { Id = 1, Title = "Rumours", Artist = "Fleetwood Mac", Genre = "Rock" }
            };

            _mockRepo.Setup(r => r.GetAllAlbumsAsync()).ReturnsAsync(fakeAlbums);

            // Act
            var result = await _service.GetAllAlbumsAsync();

            // Assert
            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().Title, Is.EqualTo("Rumours"));
        }

        [Test]
        public async Task GetAlbumByIdAsync_WhenAlbumExists_ReturnsAlbum()
        {
            // Arrange
            var fakeAlbum = new Album { Id = 1, Title = "Kind of Blue", Artist = "Miles Davis", Genre = "Jazz" };
            _mockRepo.Setup(r => r.GetAlbumByIdAsync(1)).ReturnsAsync(fakeAlbum);

            // Act
            var result = await _service.GetAlbumByIdAsync(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Kind of Blue"));
        }

        [Test]
        public async Task GetAlbumByIdAsync_WhenAlbumNotFound_ReturnsNull()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetAlbumByIdAsync(99)).ReturnsAsync((Album?)null);

            // Act
            var result = await _service.GetAlbumByIdAsync(99);

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}
