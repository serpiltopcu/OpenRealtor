using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Base
{
    public class BaseEntityConfiguration<T>(string providerName) : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(e => e.Id).HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));

            builder.Property(a => a.IsActive);

            builder.Property(e => e.CreatedDate)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(bg => bg.CreatedByUserId).IsRequired();
            builder.Property(bg => bg.DmlUserId);

            builder.Property(e => e.DmlDate)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                    .IsRequired()
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlType)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                    .HasDefaultValue("I");
        }
    }
}
