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

namespace OpenRealtor.Domain.Configurations.Definitions
{

    public class DefinitionDetailConfiguration(IHelperService helperService) : IEntityTypeConfiguration<DefinitionDetail>
    {
        public void Configure(EntityTypeBuilder<DefinitionDetail> builder)
        {
            
            builder.ToTable("DefinitionDetails");

            builder.HasKey(dd => dd.Id);

            builder.Property(dd => dd.Id).ValueGeneratedNever();

            builder.HasOne(dd => dd.Definition)
                   .WithMany()
                   .HasForeignKey(dd => dd.DefinitionId);

            builder.Property(dd => dd.Key)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(100);

            builder.Property(dd => dd.Value)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(500);

            builder.Property(dd => dd.Description).HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(500);

            builder.Property(dd => dd.Order)
                   .IsRequired();

            builder.Property(dd => dd.IsActive)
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
