using Microsoft.AspNetCore.Mvc;
using RecordShopAPI.App.Services;
using RecordShopAPI.App.Models;

namespace RecordShopAPI.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlbumsController : ControllerBase
    {
        private readonly IAlbumService _service;

        public AlbumsController(IAlbumService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Album>>> GetAllAlbums()
        {
            var albums = await _service.GetAllAlbumsAsync();
            return Ok(albums);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Album>> GetAlbumById(int id)
        {
            var album = await _service.GetAlbumByIdAsync(id);
            if (album == null)
            {
                return NotFound(new { message = $"Album with ID {id} was not found." });
            }
            return Ok(album);
        }
    }
}
