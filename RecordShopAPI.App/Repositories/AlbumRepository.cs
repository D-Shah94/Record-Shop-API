using RecordShopAPI.App.Data;
using RecordShopAPI.App.Models;

namespace RecordShopAPI.App.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly RecordShopDbContext _context;

        public AlbumRepository(RecordShopDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<Album>> GetAllAlbumsAsync() => throw new NotImplementedException();
        public Task<Album?> GetAlbumByIdAsync(int id) => throw new NotImplementedException();
        public Task<Album?> GetAlbumAsync(int id) => throw new NotImplementedException();
        public Task<Album> AddAlbumAsync(Album album) => throw new NotImplementedException();
        public Task<Album?> UpdateAlbumAsync(int id, Album album) => throw new NotImplementedException();
        public Task<bool> DeleteAlbumAsync(int id) => throw new NotImplementedException();


    }
}
