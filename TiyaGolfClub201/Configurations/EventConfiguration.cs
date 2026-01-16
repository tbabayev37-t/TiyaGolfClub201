using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiyaGolfClub201.Models;

namespace TiyaGolfClub201.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.Property(x => x.Title).IsRequired().HasMaxLength(128);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.Price).HasPrecision(10, 2);
            builder.Property(x => x.EventDate).IsRequired();
            builder.ToTable(opt =>
            {
                opt.HasCheckConstraint("CK_Event_Price", "[Price]>=0");
            });
            builder.HasOne(x => x.Location).WithMany(x => x.Events).HasForeignKey(x => x.LocationId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
