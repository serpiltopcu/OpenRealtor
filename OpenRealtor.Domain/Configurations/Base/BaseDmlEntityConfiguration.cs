using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Base
{
    public class BaseDmlEntityConfiguration<T>(string providerName) : IEntityTypeConfiguration<T> where T : BaseEntityOnlyDml
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(e => e.Id).HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));
          

            builder.Property(bg => bg.DmlUserId).IsRequired();

            builder.Property(a => a.IsActive);
            builder.Property(e => e.DmlDate)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlType)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                    .HasDefaultValue("I");
        }

    }
}
