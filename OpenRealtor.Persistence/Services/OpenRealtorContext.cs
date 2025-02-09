using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OpenRealtor.Domain.Configurations.Definitions;
using OpenRealtor.Domain.Configurations.Guides;
using OpenRealtor.Domain.Configurations.Offers;
using OpenRealtor.Domain.Configurations.Property;
using OpenRealtor.Domain.Configurations.Users;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Persistence.Services
{
    public class OpenRealtorContext : DbContext
    {
        private readonly IHelperService _helperService;

        public OpenRealtorContext(DbContextOptions<OpenRealtorContext> options, IHelperService helperService)
            : base(options)
        {
            _helperService = helperService;
        }

        // Tasarım zamanı (Design-time) için parametresiz constructor
        public OpenRealtorContext() { }

        public DbSet<User> Users { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Favourite> Favourites { get; set; }
        public DbSet<FavouriteDetail> FavouriteDetails { get; set; }
        public DbSet<Guide> Guides { get; set; }
        public DbSet<GuideDetail> GuideDetails { get; set; }
        public DbSet<GuideDetailAttachment> GuideDetailAttachments { get; set; }
        public DbSet<Definition> Definitions { get; set; }
        public DbSet<DefinitionDetail> DefinitionDetails { get; set; }
        public DbSet<BuyerGroup> BuyerGroups { get; set; }
        public DbSet<BuyerGroupMember> BuyerGroupMembers { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyDetail> PropertyDetails { get; set; }
        public DbSet<PropertyFeature> PropertyFeatures { get; set; }
        public DbSet<PropertyLocation> PropertyLocations { get; set; }
        public DbSet<PropertyAddress> PropertyAddresses { get; set; }
        public DbSet<TourRequest> TourRequests { get; set; }
        public DbSet<OfferContingency> OfferContingencies { get; set; }
        public DbSet<OfferDetail> OfferDetails { get; set; }
        public DbSet<OfferPreparationStatus> OfferPreparationStatuses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new OfferConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new FavouriteConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new FavouriteDetailConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new GuideConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new GuideDetailConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new GuideDetailAttachmentConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new DefinitionConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new DefinitionDetailConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new BuyerGroupConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new BuyerGroupMemberConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new PropertiesConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new PropertyDetailConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new PropertyFeatureConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new PropertyLocationConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new PropertyAddressConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new TourRequestConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new OfferContingencyConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new OfferDetailConfiguration(_helperService));
            modelBuilder.ApplyConfiguration(new OfferPreparationStatusConfiguration(_helperService));

            #region SeedData
            modelBuilder.Entity<Definition>().HasData(SeedData.DefinitionSeed.Data());
            modelBuilder.Entity<DefinitionDetail>().HasData(SeedData.DefinitionDetailSeed.Data());
            #endregion

            base.OnModelCreating(modelBuilder);
        }
    }
}
