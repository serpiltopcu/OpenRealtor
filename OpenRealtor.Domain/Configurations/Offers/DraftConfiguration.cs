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
    public class DraftConfiguration(string providerName) : BaseDmlEntityConfiguration<Draft>(providerName)
    {
        public override void Configure(EntityTypeBuilder<Draft> builder)
        {
            base.Configure(builder);
            builder.ToTable("Drafts");

            builder.Property(bg => bg.UserId);

            builder.Property(oc => oc.JsonData)
                     .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

            builder.Property(oc => oc.CurrentStep)
                .IsRequired();
        }
}
}
