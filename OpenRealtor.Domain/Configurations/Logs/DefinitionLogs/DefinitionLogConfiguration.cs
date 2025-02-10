using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Logs.DefinitionLogs;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Log.DefinitionLogs
{
    public class DefinitionLogConfiguration(string providerName) : IEntityTypeConfiguration<DefinitionLog>
    {
        public void Configure(EntityTypeBuilder<DefinitionLog> builder)
        {
          
            builder.ToTable("Definitions");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Id).ValueGeneratedNever();

            builder.Property(d => d.Value)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(d => d.Description)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(d => d.IsActive)
                   .IsRequired();

            builder.Property(e => e.DmlDate)
                    .IsRequired()
                  .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                 .IsRequired()
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                    .HasDefaultValue("I");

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
