using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiyaGolfClub201.Models;

namespace TiyaGolfClub201.Configurations
{
    public class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.Property(x => x.Country).IsRequired().HasMaxLength(128);
            builder.Property(x => x.City).IsRequired().HasMaxLength(128);
        }
    }
}
