using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.General
{
    public class UserRatingConfiguration(string providerName) : IEntityTypeConfiguration<UserRating>
    {
        public void Configure(EntityTypeBuilder<UserRating> builder)
        {

            builder.ToTable("UserRatings");

            builder.HasKey(e => e.Id);

            builder.Property(a => a.UserId).IsRequired();

            builder.Property(f => f.Rating).IsRequired();

            builder.Property(f => f.Comment).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(e => e.CreatedDate)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));
        }
    }
}
