using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;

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
