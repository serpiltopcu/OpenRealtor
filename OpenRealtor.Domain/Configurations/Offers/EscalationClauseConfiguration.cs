using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Offers
{
 public   class EscalationClauseConfiguration(string providerName) : BaseEntityConfiguration<EscalationClause>(providerName)
    {
        public override void Configure(EntityTypeBuilder<EscalationClause> builder)
        {
            base.Configure(builder);
            builder.ToTable("EscalationClauses");

            builder.Property(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.MaximumOfferPrice)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.IncrementAmount)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));
        }
    }
}