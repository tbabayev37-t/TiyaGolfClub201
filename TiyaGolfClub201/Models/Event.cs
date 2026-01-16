using TiyaGolfClub201.Models.Common;

namespace TiyaGolfClub201.Models
{
    public class Event:BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; } 
        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;
    }
}
