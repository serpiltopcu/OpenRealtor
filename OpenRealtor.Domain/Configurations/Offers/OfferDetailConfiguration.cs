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

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferDetailConfiguration(IHelperService helperService) : BaseDmlEntityConfiguration<OfferDetail>(helperService)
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
                     .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

            builder.Property(od => od.LoanCommitmentDate)
                   .IsRequired()
                      .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

            builder.Property(od => od.InspectionDate)
                   .IsRequired()
                      .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

            builder.Property(od => od.InspectionRevokeDate)
                   .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

            builder.Property(od => od.DefectAllowanceDate)
                   .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

            builder.Property(od => od.PestInspectionDate)
                   .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()))
                   .IsRequired();

            builder.Property(od => od.PestInspectionRevokeDate)
                   .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType()));

            builder.Property(od => od.Note)
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(2000);
        }
    }

}
