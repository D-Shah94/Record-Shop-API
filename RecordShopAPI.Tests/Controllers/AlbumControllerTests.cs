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
    }
}