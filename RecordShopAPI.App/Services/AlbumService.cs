using RecordShopAPI.App.Data;
using RecordShopAPI.App.Models;
using RecordShopAPI.App.Repositories;

namespace RecordShopAPI.App.Services
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _repository;

        public AlbumService(IAlbumRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Album>> GetAllAlbumsAsync()
        {
            return await _repository.GetAllAlbumsAsync();
        }

        public async Task<Album?> GetAlbumByIdAsync(int id)
        {
            return await _repository.GetAlbumByIdAsync(id);
        }

        public Task<Album> AddAlbumAsync(Album album) => throw new NotImplementedException();
        public Task<Album?> UpdateAlbumAsync(int id, Album album) => throw new NotImplementedException();
        public Task<bool> DeleteAlbumAsync(int id) => throw new NotImplementedException();
    }
}
