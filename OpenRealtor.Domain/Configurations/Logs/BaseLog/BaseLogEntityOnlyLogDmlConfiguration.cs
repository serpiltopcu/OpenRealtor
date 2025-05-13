using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.BaseLog
{
    public class BaseLogEntityOnlyLogDmlConfiguration<T>(string providerName) : IEntityTypeConfiguration<T> where T : BaseLogEntityOnlyLogDml
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.LogDate)
               .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
               .IsRequired()
               .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.LogType)
                  .IsRequired()
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                  .HasDefaultValue("I");
        }

    }
}
