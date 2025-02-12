using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.OfferLogs
{
    public class OfferDetailLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<OfferDetailLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferDetailLog> builder)
        {
            base.Configure(builder);

            builder.ToTable("OfferDetails");

            builder.Property(bg => bg.OfferId)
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
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));
        }
    }

}
