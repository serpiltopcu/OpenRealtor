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
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Users
{
    public class BuyerGroupMemberConfiguration(string providerName) : BaseDmlEntityConfiguration<BuyerGroupMember>(providerName)
    {
        public override void Configure(EntityTypeBuilder<BuyerGroupMember> builder)
        {
            base.Configure(builder);
            builder.ToTable("BuyerGroupMembers");

            builder.HasOne(bgm => bgm.BuyerGroup)
                   .WithMany()
                   .HasForeignKey(bgm => bgm.BuyerGroupId).IsRequired().OnDelete(DeleteBehavior.NoAction);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(u => u.LastName)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(u => u.Email)
                   .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
        }
    }
}
