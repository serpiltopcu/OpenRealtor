using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Property;

public class PropertyAddressConfiguration(string providerName) : BaseEntityConfiguration<PropertyAddress>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyAddress> builder)
    {
        base.Configure(builder);
        builder.ToTable("PropertyAddresses");

        builder.HasOne(bg => bg.Property)
                .WithMany()
                .HasForeignKey(bg => bg.PropertyId)
                .IsRequired();

        builder.Property(pa => pa.Address)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

        builder.Property(pa => pa.City)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pa => pa.State)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pa => pa.ZipCode)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

        builder.Property(pa => pa.Country)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
    }
}
