using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;

namespace OpenRealtor.Domain.Configurations.Users
{
    public class FavouriteConfiguration(string providerName) : BaseEntityConfiguration<Favourite>(providerName)
    {
        public override void Configure(EntityTypeBuilder<Favourite> builder)
        {
            base.Configure(builder);

            builder.ToTable("Favourites");
             

            builder.HasOne(f => f.User)
                   .WithMany()
                   .HasForeignKey(f => f.UserId).IsRequired();

            builder.Property(f => f.Title)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.IsActive)
                   .IsRequired();
        }
    }
}
