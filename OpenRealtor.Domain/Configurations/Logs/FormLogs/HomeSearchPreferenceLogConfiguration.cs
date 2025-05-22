using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Form;
using OpenRealtor.Domain.Entities.Logs.FormLogs;
using OpenRealtor.Domain.Configurations.Log.BaseLog;

namespace OpenRealtor.Domain.Configurations.Form
{
    public class HomeSearchPreferenceLogConfiguration(string providerName) : BaseLogEntityConfiguration<HomeSearchPreferenceLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<HomeSearchPreferenceLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("HomeSearchPreferenceLogs");

            builder.Property(o => o.HomeSearchPreferenceId)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetIntType(), providerName));

            builder.Property(oc => oc.PriceMin)
                      .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.PriceMax)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.HomeTypeSingle).IsRequired();
            builder.Property(oc => oc.HomeTypeMulti).IsRequired();
            builder.Property(oc => oc.HomeTypeCombo).IsRequired();

            builder.Property(oc => oc.BuyingTimelineKey)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.PreferredCities)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.BedroomCount).IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName));

            builder.Property(oc => oc.MustHaves)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.NiceToHaves)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.Name)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(oc => oc.Email)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(oc => oc.ReferralSourceKey)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);


        }
    }
}
