using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;

namespace OpenRealtor.Domain.Configurations.Users
{
    public class FavouriteDetailConfiguration(IHelperService helperService) : BaseEntityConfiguration<FavouriteDetail>(helperService)
    {
        public void Configure(EntityTypeBuilder<FavouriteDetail> builder)
        {
            
            builder.ToTable("FavouriteDetails");

             
            builder.HasKey(fd => fd.Id);

            builder.HasOne(fd => fd.Favourite)
                   .WithMany()
                   .HasForeignKey(fd => fd.FavouriteId);

            builder.HasOne(fd => fd.Property)
                   .WithMany()
                   .HasForeignKey(fd => fd.PropertyId);

            builder.Property(fd => fd.IsActive)
                   .IsRequired();
        }
    }
}
