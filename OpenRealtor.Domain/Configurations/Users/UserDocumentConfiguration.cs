using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Users
{
    public class UserDocumentConfiguration(string providerName) : BaseEntityConfiguration<UserDocument>(providerName)
    {
        public override void Configure(EntityTypeBuilder<UserDocument> builder)
        {
            base.Configure(builder);
            builder.ToTable("UserDocuments");

            builder.Property(bg => bg.UserId)
                  .IsRequired();

            builder.Property(od => od.File)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetVarBinaryType(), providerName));

            builder.Property(od => od.ContentType)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

            builder.Property(od => od.FileName)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

            builder.Property(od => od.DocumentTypeKey)
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));
        }
    }

}
