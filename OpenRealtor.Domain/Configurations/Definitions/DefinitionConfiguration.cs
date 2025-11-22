namespace OpenRealtor.Domain.Configurations.Definitions
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using OpenRealtor.Domain.Entities.Definitions;
    using OpenRealtor.Domain.Helpers;

    public class DefinitionConfiguration(string providerName) : IEntityTypeConfiguration<Definition>
    {
        public void Configure(EntityTypeBuilder<Definition> builder)
        {
            builder.ToTable("Definitions");

            builder.Property(d => d.Id).HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));

            builder.Property(d => d.Value)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(d => d.Description)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(d => d.IsActive)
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
