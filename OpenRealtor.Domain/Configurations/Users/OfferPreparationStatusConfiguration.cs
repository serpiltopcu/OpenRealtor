using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Configurations.Users
{
    public class OfferPreparationStatusConfiguration(string providerName) : BaseDmlEntityConfiguration<OfferPreparationStatus>(providerName)
    {
        public void Configure(EntityTypeBuilder<OfferPreparationStatus> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferPreparationStatuses");

            builder.HasOne(ops => ops.User)
                   .WithMany()
                   .HasForeignKey(ops => ops.UserId).IsRequired();

            builder.Property(ops => ops.HasPreApproval)
                   .IsRequired();

            builder.Property(ops => ops.HasInitialDeposit)
                   .IsRequired();

            builder.Property(ops => ops.HideOfferPage)
                   .IsRequired();
        }
    }
}
