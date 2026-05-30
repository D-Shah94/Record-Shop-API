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

        public async Task<Album> AddAlbumAsync(Album album)
        {
            // Business rule: release year must be realistic
            if (album.ReleaseYear < 1900 || album.ReleaseYear > DateTime.UtcNow.Year + 1)
            {
                throw new ArgumentException($"Release year {album.ReleaseYear} is not valid. Must be between 1900 and {DateTime.UtcNow.Year + 1}.");
            }
            return await _repository.AddAlbumAsync(album);
        }

        public async Task<Album?> UpdateAlbumAsync(int id, Album album)
        {
            return await _repository.UpdateAlbumAsync(id, album);
        }

        public async Task<bool> DeleteAlbumAsync(int id)
        {
            return await _repository.DeleteAlbumAsync(id);
        }
    }
}
