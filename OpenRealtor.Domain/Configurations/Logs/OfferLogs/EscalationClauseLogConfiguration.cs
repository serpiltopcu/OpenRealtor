using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
  public  class EscalationClauseLogConfiguration(string providerName) : IEntityTypeConfiguration<EscalationClauseLog>
    {
        public void Configure(EntityTypeBuilder<EscalationClauseLog> builder)
        {
            builder.ToTable("EscalationClauselogs");

            builder.HasKey(e => e.Id);
            builder.HasKey(e => e.OfferId);

            builder.Property(oc => oc.MaximumOfferPrice)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.IncrementAmount)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.IsActive).HasDefaultValue(true);

        }
    }
}
