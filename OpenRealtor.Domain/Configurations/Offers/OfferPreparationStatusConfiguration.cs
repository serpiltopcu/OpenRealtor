using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferPreparationStatusConfiguration(string providerName) : BaseDmlEntityConfiguration<OfferPreparationStatus>(providerName)
    {
        public void Configure(EntityTypeBuilder<OfferPreparationStatus> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferPreparationStatuses");

            builder.Property(ops => ops.UserId).IsRequired();

            builder.Property(ops => ops.HasPreApproval)
                   .IsRequired();

            builder.Property(ops => ops.HasInitialDeposit)
                   .IsRequired();
        }
    }
}
