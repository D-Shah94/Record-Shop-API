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

        [HttpPost]
        public async Task<ActionResult<Album>> PostAlbum([FromBody] Album album)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _service.AddAlbumAsync(album);
                return CreatedAtAction(nameof(GetAlbumById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Album>> PutAlbum(int id, [FromBody] Album album)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateAlbumAsync(id, album);
            if (updated == null)
                return NotFound(new { message = $"Album with ID {id} was not found." });

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlbum(int id)
        {
            var success = await _service.DeleteAlbumAsync(id);
            if (!success)
                return NotFound(new { message = $"Album with ID {id} was not found." });

            return NoContent();
        }
    }
}
