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
using OpenRealtor.Domain.Configurations.Log.BaseLog;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
  public  class EscalationClauseLogConfiguration(string providerName) : BaseLogEntityOnlyLogDmlConfiguration<EscalationClauseLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<EscalationClauseLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("EscalationClauseLogs");
            builder.Property(e => e.OfferId).IsRequired();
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
