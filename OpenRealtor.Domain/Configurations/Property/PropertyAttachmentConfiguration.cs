using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Property
{
    public class PropertyAttachmentConfiguration(string providerName) : BaseDmlEntityConfiguration<PropertyAttachment>(providerName)
    {
        public override void Configure(EntityTypeBuilder<PropertyAttachment> builder)
        {
            base.Configure(builder);
            builder.ToTable("PropertyAttachments");

            builder.HasOne(bg => bg.Property)
                  .WithMany()
                  .HasForeignKey(bg => bg.PropertyId)
                  .IsRequired();

            builder.Property(tr => tr.Url)
                  .IsRequired()
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName)); ;

            builder.Property(tr => tr.IsActive)
                   .IsRequired();
        }
    }
}
