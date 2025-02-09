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

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferDetailConfiguration(string providerName) : BaseDmlEntityConfiguration<OfferDetail>(providerName)
    {
        public void Configure(EntityTypeBuilder<OfferDetail> builder)
        {

            builder.ToTable("OfferDetails");


            builder.HasKey(od => od.Id);

            builder.HasOne(bg => bg.Offer)
                  .WithMany()
                  .HasForeignKey(bg => bg.OfferId)
                  .IsRequired();

            builder.Property(od => od.LoanApplicationDate)
                   .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(od => od.LoanCommitmentDate)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(od => od.InspectionDate)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(od => od.InspectionRevokeDate)
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(od => od.DefectAllowanceDate)
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(od => od.PestInspectionDate)
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                   .IsRequired();

            builder.Property(od => od.PestInspectionRevokeDate)
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(od => od.Note)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(2000);
        }
    }

}
