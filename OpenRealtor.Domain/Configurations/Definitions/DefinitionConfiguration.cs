using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Definitions
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using OpenRealtor.Domain.Entities.Definitions;
    using OpenRealtor.Domain.Helpers;
    using OpenRealtor.Domain.Interfaces;

    public class DefinitionConfiguration(string providerName) : IEntityTypeConfiguration<Definition>
    {
        public void Configure(EntityTypeBuilder<Definition> builder)
        {
          
            builder.ToTable("Definitions");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Id).ValueGeneratedNever();

            builder.Property(d => d.Value)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(255);

            builder.Property(d => d.Description)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(500);

            builder.Property(d => d.IsActive)
                   .IsRequired();

            builder.Property(e => e.DmlDate)
                    .IsRequired()
                  .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                 .IsRequired()
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                 .HasMaxLength(10)
                    .HasDefaultValue("I");
        }
    }

}
