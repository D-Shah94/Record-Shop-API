using Microsoft.AspNetCore.Mvc;
using RecordShopAPI.App.Services;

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

        // Endpoints will be added incrementally 
    }
}
