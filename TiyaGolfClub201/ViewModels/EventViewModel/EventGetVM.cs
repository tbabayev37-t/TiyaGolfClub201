using TiyaGolfClub201.Models.Common;

namespace TiyaGolfClub201.ViewModels.EventViewModel
{
    public class EventGetVM:BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateOnly EventDate { get; set; }
        public string LocationCountry { get; set; } = null!;
        public string LocationCity { get; set; } = null!;
    }
}
