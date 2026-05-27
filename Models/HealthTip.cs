using System.ComponentModel.DataAnnotations;

namespace TelemedicinePlatform.Models
{
    public class HealthTip
    {
        [Key]
        public int TipId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}