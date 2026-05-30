using Microsoft.EntityFrameworkCore;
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

        public async Task<IEnumerable<Album>> GetAllAlbumsAsync()
        {
            return await _context.Albums.ToListAsync();
        }

        public async Task<Album?> GetAlbumByIdAsync(int id)
        {
            return await _context.Albums.FindAsync(id);
        }

        public Task<Album> AddAlbumAsync(Album album) => throw new NotImplementedException();
        public Task<Album?> UpdateAlbumAsync(int id, Album album) => throw new NotImplementedException();
        public Task<bool> DeleteAlbumAsync(int id) => throw new NotImplementedException();


    }
}
