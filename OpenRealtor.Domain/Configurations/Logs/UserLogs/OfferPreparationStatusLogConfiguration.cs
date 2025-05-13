using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class OfferPreparationStatusLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<OfferPreparationStatusLog>(providerName)
    {
        public void Configure(EntityTypeBuilder<OfferPreparationStatusLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferPreparationStatusLogs");

            builder.Property(ops => ops.UserId).IsRequired();

            builder.Property(ops => ops.HasPreApproval)
                   .IsRequired();

            builder.Property(ops => ops.HasInitialDeposit)
                   .IsRequired();

            builder.Property(ops => ops.HideOfferPage)
                   .IsRequired();
        }
    }
}
