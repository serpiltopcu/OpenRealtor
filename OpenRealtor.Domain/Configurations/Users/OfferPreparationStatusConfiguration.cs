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

namespace OpenRealtor.Domain.Configurations.Users
{
    public class OfferPreparationStatusConfiguration(string providerName) : BaseDmlEntityConfiguration<OfferPreparationStatus>(providerName)
    {
        public void Configure(EntityTypeBuilder<OfferPreparationStatus> builder)
        {
            
            builder.ToTable("OfferPreparationStatuses");

            builder.HasKey(ops => ops.Id);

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
