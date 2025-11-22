using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Definitions
{

    public class DefinitionDetailConfiguration(string providerName) : IEntityTypeConfiguration<DefinitionDetail>
    {
        public void Configure(EntityTypeBuilder<DefinitionDetail> builder)
        {

            builder.ToTable("DefinitionDetails");

            builder.HasKey(dd =>  dd.Id );
            builder.Property(dd => dd.Id).HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));

            builder.Property(dd => dd.DefinitionId).IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));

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
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                    .HasDefaultValue("I");
        }
    }
}
