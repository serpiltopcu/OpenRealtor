using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Configurations.Offers;

public class OfferConfiguration(string providerName) : BaseEntityConfiguration<Offer>(providerName)
{
    public new void Configure(EntityTypeBuilder<Offer> builder)
    {

        builder.ToTable("Offers");

        builder.HasKey(o => o.Id);

        builder.HasOne(bg => bg.Property)
            .WithMany()
            .HasForeignKey(bg => bg.PropertyId)
            .IsRequired();

        builder.HasOne(bg => bg.User)
               .WithMany()
               .HasForeignKey(bg => bg.UserId)
               .IsRequired();

        builder.Property(o => o.OfferAmount)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.InitialDeposit)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.StatusKey)
            .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(50);

        builder.Property(o => o.ClosingDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.ExpirationDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.DownPaymentTypeKey)
            .IsRequired()
              .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(50);

        builder.Property(o => o.DownPayment)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(100);
    }
}


