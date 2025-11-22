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
    public class CoBuyerLogConfiguration(string providerName) : BaseLogEntityConfiguration<CoBuyerLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<CoBuyerLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("_LogCoBuyers");

            builder.Property(e => e.CoBuyerLId).IsRequired();
            builder.Property(e => e.OfferId).IsRequired();

            builder.Property(oc => oc.FirstName)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.LastName)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.Email)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.PhoneNumber)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsSameAddressWithBuyer);

            builder.Property(oc => oc.Address)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

            builder.Property(oc => oc.SignatureBase64)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

            builder.Property(oc => oc.SignatureDate)
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                  ;
        }
    }
}
