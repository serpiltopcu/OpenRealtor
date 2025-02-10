using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Entities.Logs.DefinitionLogs;

namespace OpenRealtor.Domain.Configurations.Log.DefinitionLogs
{

    public class DefinitionDetailLogConfiguration(string providerName) : IEntityTypeConfiguration<DefinitionDetailLog>
    {
        public void Configure(EntityTypeBuilder<DefinitionDetailLog> builder)
        {
            
            builder.ToTable("DefinitionDetails");

            builder.HasKey(dd => dd.Id);

            builder.Property(dd => dd.Id).ValueGeneratedNever();

            builder.Property(dd => dd.DefinitionId).IsRequired()  ;

            builder.Property(dd => dd.Key)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(dd => dd.Value)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(dd => dd.Description).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(dd => dd.Order)
                   .IsRequired();

            builder.Property(dd => dd.IsActive)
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
