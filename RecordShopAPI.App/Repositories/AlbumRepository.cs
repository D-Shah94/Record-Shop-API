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

        public async Task<Album> AddAlbumAsync(Album album)
        {
            await _context.Albums.AddAsync(album);
            await _context.SaveChangesAsync();
            return album;
        }

        public async Task<Album?> UpdateAlbumAsync(int id, Album album)
        {
            var existing = await _context.Albums.FindAsync(id);
            if (existing == null) return null;

            existing.Title = album.Title;
            existing.Artist = album.Artist;
            existing.ReleaseYear = album.ReleaseYear;
            existing.Genre = album.Genre;
            existing.Stock = album.Stock;

            await _context.SaveChangesAsync();
            return existing;
        }

        public Task<bool> DeleteAlbumAsync(int id) => throw new NotImplementedException();


    }
}
