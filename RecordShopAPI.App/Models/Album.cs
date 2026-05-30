using System.ComponentModel.DataAnnotations;

namespace RecordShopAPI.App.Models
{
    public class Album
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Artist { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        [Required]
        [StringLength(100)]
        public string Genre {  get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int Stock {  get; set; }
    }
}
