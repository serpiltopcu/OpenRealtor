using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;

namespace OpenRealtor.Domain.Configurations.Log.OfferLogs
{
    public class OfferContingencyLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<OfferContingencyLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingencyLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferContingencies");
             
            builder.Property(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.ContingencyTypeKey)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));
        }
    }
}
