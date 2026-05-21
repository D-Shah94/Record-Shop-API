using RecordShopAPI.App.Models;

namespace RecordShopAPI.App.Repositories
{
    public interface IAlbumRepository
    {
        Task<IEnumerable><Album> GetAllAlbumsAsync();
        Task<Album?> GetAlbumIDAsync(int id);
        Task<Album> AddAlbumAsync(Album album);
        Task<Album?> UpdateAlbumAsync(int id, Album album);
        Task<bool> DeleteAlbumAsync(int id);

    }
}
