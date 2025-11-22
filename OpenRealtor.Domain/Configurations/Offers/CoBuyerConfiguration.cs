using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class CoBuyerConfiguration(string providerName) : BaseEntityConfiguration<CoBuyer>(providerName)
    {
        public override void Configure(EntityTypeBuilder<CoBuyer> builder)
        {
            base.Configure(builder);
            builder.ToTable("CoBuyers");

            builder.Property(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.FirstName)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.LastName)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.Email)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.PhoneNumber)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsSameAddressWithBuyer).IsRequired();

            builder.Property(oc => oc.Address)
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

            builder.Property(oc => oc.SignatureBase64)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

            builder.Property(oc => oc.SignatureDate)
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                   ;
        }
    }
}
