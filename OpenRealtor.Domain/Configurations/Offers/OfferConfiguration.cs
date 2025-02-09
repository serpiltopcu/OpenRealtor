using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Configurations.Offers;

public class OfferConfiguration(IHelperService helperService) : BaseEntityConfiguration<Offer>(helperService)
{
    public new void Configure(EntityTypeBuilder<Offer> builder)
    {

        builder.ToTable("Offers");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.OfferAmount)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(18, 2)));

        builder.Property(o => o.InitialDeposit)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(18, 2)));

        builder.Property(o => o.StatusKey)
            .IsRequired()
             .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(50);

        builder.Property(o => o.ClosingDate)
             .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

        builder.Property(o => o.ExpirationDate)
             .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

        builder.Property(o => o.DownPaymentTypeKey)
            .IsRequired()
              .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(50);

        builder.Property(o => o.DownPayment)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(100);
    }
}


