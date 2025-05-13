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
    public class CoBuyerLogConfiguration(string providerName) : BaseLogEntityOnlyLogDmlConfiguration<CoBuyerLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<CoBuyerLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("CoBuyerLogs");

            builder.Property(e => e.OfferId).IsRequired();
            builder.Property(oc => oc.FirstName)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.LastName)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.Email)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.PhoneNumber)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsSameAddressWithBuyer).IsRequired();

            builder.Property(oc => oc.Address)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

            builder.Property(oc => oc.IsActive)
                     .IsRequired()
                     .HasDefaultValue(true);

        }
    }
}
