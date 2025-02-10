using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class OfferPreparationStatusLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<OfferPreparationStatusLog>(providerName)
    {
        public void Configure(EntityTypeBuilder<OfferPreparationStatusLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferPreparationStatuses");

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
