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
    public class BuyerGroupMemberConfiguration(string providerName) : BaseDmlEntityConfiguration<BuyerGroupMember>(providerName)
    {
        public void Configure(EntityTypeBuilder<BuyerGroupMember> builder)
        {
            
            builder.ToTable("BuyerGroupMembers");

             
            builder.HasKey(bgm => bgm.Id);

            builder.HasOne(bgm => bgm.BuyerGroup)
                   .WithMany()
                   .HasForeignKey(bgm => bgm.BuyerGroupId).IsRequired();

            builder.HasOne(bgm => bgm.User)
                   .WithMany()
                   .HasForeignKey(bgm => bgm.UserId).IsRequired();
        }
    }
}
