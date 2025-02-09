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

    public class DefinitionConfiguration(IHelperService helperService) : IEntityTypeConfiguration<Definition>
    {
        public void Configure(EntityTypeBuilder<Definition> builder)
        {
            
            builder.ToTable("Definitions");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Id).ValueGeneratedNever();

            builder.Property(d => d.Value)
                   .IsRequired()
                   .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(255);

            builder.Property(d => d.Description)
                    .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(500);

            builder.Property(d => d.IsActive)
                   .IsRequired();

            builder.Property(e => e.DmlDate)
                    .IsRequired()
                  .HasDefaultValueSql(helperService.GetCurrentTimestampFunction());

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                 .IsRequired()
                 .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                 .HasMaxLength(10)
                    .HasDefaultValue("I");
        }
    }

}
