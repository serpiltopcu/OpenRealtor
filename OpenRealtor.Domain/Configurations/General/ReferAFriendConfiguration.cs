using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.General
{
    public class ReferAFriendConfiguration(string providerName) : IEntityTypeConfiguration<ReferAFriend>
    {
        public void Configure(EntityTypeBuilder<ReferAFriend> builder)
        {
            builder.ToTable("ReferAFriends");
           
            builder.HasKey(e => e.Id);
            
            builder.Property(a => a.Id);

            builder.Property(f => f.YourName)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

            builder.Property(f => f.YourEmail)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.TheirName)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

            builder.Property(f => f.TheirEmail)
                 .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.CreatedByUserId)
                 .IsRequired()
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));
           
            builder.Property(f => f.StatusKey)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

            builder.Property(e => e.CreatedDate)
                    .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));
        }
    }
}
