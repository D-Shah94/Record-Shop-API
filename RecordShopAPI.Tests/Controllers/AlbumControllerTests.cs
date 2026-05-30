using Microsoft.AspNetCore.Mvc;
using Moq;
using RecordShopAPI.App.Controllers;
using RecordShopAPI.App.Models;
using RecordShopAPI.App.Services;

namespace RecordShopAPI.Tests.Controllers
{
    [TestFixture]
    public class AlbumsControllerTests
    {
        private Mock<IAlbumService> _mockService = null!;
        private AlbumsController _controller = null!;

        [SetUp]
        public void SetUp()
        {
            _mockService = new Mock<IAlbumService>();
            _controller = new AlbumsController(_mockService.Object);
        }

        [Test]
        public async Task GetAllAlbums_ReturnsOkResult_WithListOfAlbums()
        {
            // Arrange
            var fakeAlbums = new List<Album>
            {
                new Album { Id = 1, Title = "Rumours", Artist = "Fleetwood Mac", Genre = "Rock" }
            };
            _mockService.Setup(s => s.GetAllAlbumsAsync()).ReturnsAsync(fakeAlbums);

            // Act
            var response = await _controller.GetAllAlbums();

            // Assert
            var okResult = response.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));

            var albums = okResult.Value as IEnumerable<Album>;
            Assert.That(albums!.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetAllAlbums_WhenNoAlbums_ReturnsOkWithEmptyList()
        {
            // Arrange
            _mockService.Setup(s => s.GetAllAlbumsAsync()).ReturnsAsync(new List<Album>());

            // Act
            var response = await _controller.GetAllAlbums();

            // Assert
            var okResult = response.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            var albums = okResult!.Value as IEnumerable<Album>;
            Assert.That(albums, Is.Empty);
        }

        [Test]
        public async Task GetAlbumById_WhenAlbumExists_ReturnsOk()
        {
            // Arrange
            var fakeAlbum = new Album { Id = 1, Title = "Kind of Blue", Artist = "Miles Davis", Genre = "Jazz" };
            _mockService.Setup(s => s.GetAlbumByIdAsync(1)).ReturnsAsync(fakeAlbum);

            // Act
            var response = await _controller.GetAlbumById(1);

            // Assert
            var okResult = response.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task GetAlbumById_WhenAlbumNotFound_Returns404()
        {
            // Arrange
            _mockService.Setup(s => s.GetAlbumByIdAsync(999)).ReturnsAsync((Album?)null);

            // Act
            var response = await _controller.GetAlbumById(999);

            // Assert
            var notFoundResult = response.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);
            Assert.That(notFoundResult!.StatusCode, Is.EqualTo(404));
        }
    }
}