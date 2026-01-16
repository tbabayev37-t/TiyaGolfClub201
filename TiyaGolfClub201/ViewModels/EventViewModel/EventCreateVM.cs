using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TiyaGolfClub201.ViewModels.EventViewModel
{
    public class EventCreateVM
    {
        [Required,MaxLength(128),MinLength(3)]
        public string Title { get; set; } = string.Empty;
        [Required, MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public DateOnly EventDate { get; set; }
        [Required]
        public int LocationId { get; set; }
    }
}
