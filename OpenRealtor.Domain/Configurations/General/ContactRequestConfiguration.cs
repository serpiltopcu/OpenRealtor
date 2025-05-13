using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.General
{
 public   class ContactRequestConfiguration(string providerName) : BaseEntityConfiguration<ContactRequest>(providerName)
    {
        public override void Configure(EntityTypeBuilder<ContactRequest> builder)
        {
            base.Configure(builder);

            builder.ToTable("ContactRequests");

            builder.Property(f => f.Name)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.Email)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.Message)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

            builder.Property(f => f.StatusKey)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

        }
    }
}

