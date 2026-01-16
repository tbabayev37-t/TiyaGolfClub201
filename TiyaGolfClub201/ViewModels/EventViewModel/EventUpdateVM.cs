using System.ComponentModel.DataAnnotations;
using TiyaGolfClub201.Models.Common;

namespace TiyaGolfClub201.ViewModels.EventViewModel
{
    public class EventUpdateVM:BaseEntity
    {
        [Required, MaxLength(128), MinLength(3)]
        public string Title { get; set; } = string.Empty;
        [Required, MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public DateOnly EventDate { get; set; }
        [Required]
        public int LocationId { get; set; }

    }
}
