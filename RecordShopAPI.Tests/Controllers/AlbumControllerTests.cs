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

        [Test]
        public async Task PostAlbum_WithValidAlbum_Returns201Created()
        {
            // Arrange
            var album = new Album { Title = "Rumours", Artist = "Fleetwood Mac", Genre = "Rock", ReleaseYear = 1977, Stock = 10 };
            _mockService.Setup(s => s.AddAlbumAsync(album)).ReturnsAsync(album);

            // Act
            var response = await _controller.PostAlbum(album);

            // Assert
            var createdResult = response.Result as CreatedAtActionResult;
            Assert.That(createdResult, Is.Not.Null);
            Assert.That(createdResult!.StatusCode, Is.EqualTo(201));
        }

        [Test]
        public async Task PostAlbum_WithInvalidYear_ReturnsBadRequest()
        {
            // Arrange
            var album = new Album { Title = "Bad Year", Artist = "Test", Genre = "Pop", ReleaseYear = 2999 };
            _mockService.Setup(s => s.AddAlbumAsync(album)).ThrowsAsync(new ArgumentException("Release year 2999 is not valid."));

            // Act
            var response = await _controller.PostAlbum(album);

            // Assert
            var badRequest = response.Result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest!.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task PutAlbum_WhenAlbumExists_ReturnsOkWithUpdatedAlbum()
        {
            var album = new Album { Id = 1, Title = "Updated", Artist = "Artist", Genre = "Rock", ReleaseYear = 2000 };
            _mockService.Setup(s => s.UpdateAlbumAsync(1, album)).ReturnsAsync(album);

            var response = await _controller.PutAlbum(1, album);

            var okResult = response.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task PutAlbum_WhenAlbumNotFound_Returns404()
        {
            var album = new Album { Id = 1, Title = "Ghost", Artist = "Nobody", Genre = "Pop", ReleaseYear = 2000 };
            _mockService.Setup(s => s.UpdateAlbumAsync(1, album)).ReturnsAsync((Album?)null);

            var response = await _controller.PutAlbum(1, album);

            var notFound = response.Result as NotFoundObjectResult;
            Assert.That(notFound, Is.Not.Null);
        }

        [Test]
        public async Task DeleteAlbum_WhenAlbumExists_Returns204NoContent()
        {
            _mockService.Setup(s => s.DeleteAlbumAsync(1)).ReturnsAsync(true);

            var response = await _controller.DeleteAlbum(1);

            var noContent = response as NoContentResult;
            Assert.That(noContent, Is.Not.Null);
            Assert.That(noContent!.StatusCode, Is.EqualTo(204));
        }

        [Test]
        public async Task DeleteAlbum_WhenAlbumNotFound_Returns404()
        {
            _mockService.Setup(s => s.DeleteAlbumAsync(999)).ReturnsAsync(false);

            var response = await _controller.DeleteAlbum(999);

            var notFound = response as NotFoundObjectResult;
            Assert.That(notFound, Is.Not.Null);
        }
    }
}