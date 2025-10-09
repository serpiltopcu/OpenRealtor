using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.HomeSearchPreferenceLogs;

namespace OpenRealtor.Domain.Configurations.Logs.HomeSearchPreferenceLogs
{
    public class HomeSearchPreferenceLogConfiguration(string providerName) : BaseLogEntityConfiguration<HomeSearchPreferenceLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<HomeSearchPreferenceLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("_LogHomeSearchPreferences");

            builder.Property(o => o.HomeSearchPreferenceId)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));

            builder.Property(oc => oc.MinPrice)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.MaxPrice)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.HomeTypeKeys).IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(1000), providerName));

            builder.Property(oc => oc.BuyingTimeframeKey)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.WantToLiveInKeys)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.BedroomCountKey).IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName));

            builder.Property(oc => oc.BathroomCountKey).IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName));

            builder.Property(oc => oc.MustToHaveKeys)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.NewMustOptions)
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.NiceToHaveKeys)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.NewNiceOptions)
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(oc => oc.Name)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(oc => oc.Email)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(oc => oc.Phone)
                  .IsRequired()
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(oc => oc.StatusKey)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsProvidedRegister)
                   .IsRequired();

            builder.Property(oc => oc.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);
        }
    }
}
