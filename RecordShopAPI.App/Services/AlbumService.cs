using RecordShopAPI.App.Data;
using RecordShopAPI.App.Models;
using RecordShopAPI.App.Repositories;

namespace RecordShopAPI.App.Services
{
    public class AlbumService :IAlbumService
    {
        private readonly IAlbumRepository _repository;

        public AlbumService(IAlbumRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Album>> GetAllAlbumsAsync() => throw new NotImplementedException();
        public Task<Album?> GetAlbumByIdAsync(int id) => throw new NotImplementedException();
        public Task<Album?> GetAlbumAsync(int id) => throw new NotImplementedException();
        public Task<Album> AddAlbumAsync(Album album) => throw new NotImplementedException();
        public Task<Album?> UpdateAlbumAsync(int id, Album album) => throw new NotImplementedException();
        public Task<bool> DeleteAlbumAsync(int id) => throw new NotImplementedException();
    }
}
