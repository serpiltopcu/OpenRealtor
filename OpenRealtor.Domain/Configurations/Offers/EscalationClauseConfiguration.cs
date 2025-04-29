using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Offers
{
 public   class EscalationClauseConfiguration(string providerName) : IEntityTypeConfiguration<EscalationClause>
    {
        public void Configure(EntityTypeBuilder<EscalationClause> builder)
        {
            builder.ToTable("EscalationClauses");

            builder.HasKey(e => e.Id);

            builder.HasOne(bg => bg.Offer)
             .WithMany()
             .HasForeignKey(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.MaximumOfferPrice)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.IncrementAmount)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.IsActive).HasDefaultValue(true);
        }
    }
}