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
    public class OpenRealtorContext : DbContext, IOpenRealtorContext
    {
        public OpenRealtorContext(DbContextOptions<OpenRealtorContext> options)
            : base(options)
        {
        }

        public OpenRealtorContext() { }

        public DbSet<Agent> Agents { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Favourite> Favourites { get; set; }
        public DbSet<FavouriteDetail> FavouriteDetails { get; set; }
        public DbSet<Guide> Guides { get; set; }
        public DbSet<GuideDetail> GuideDetails { get; set; }
        public DbSet<GuideDetailAttachment> GuideDetailAttachments { get; set; }
        public DbSet<DefinitionLog> Definitions { get; set; }
        public DbSet<DefinitionDetailLog> DefinitionDetails { get; set; }
        public DbSet<BuyerGroup> BuyerGroups { get; set; }
        public DbSet<BuyerGroupMember> BuyerGroupMembers { get; set; }
        public DbSet<Properties> Properties { get; set; }
        public DbSet<PropertyDetail> PropertyDetails { get; set; }
        public DbSet<PropertyFeature> PropertyFeatures { get; set; }
        public DbSet<PropertyLocation> PropertyLocations { get; set; }
        public DbSet<PropertyAddress> PropertyAddresses { get; set; }
        public DbSet<TourRequest> TourRequests { get; set; }
        public DbSet<OfferContingency> OfferContingencies { get; set; }
        public DbSet<OfferDetail> OfferDetails { get; set; }
        public DbSet<OfferPreparationStatus> OfferPreparationStatuses { get; set; }
        public DbSet<EmailHistory> EmailHistories { get; set; }
        public DbSet<SmsValidation> SmsValidations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var providerName = this.Database.ProviderName;


            modelBuilder.ApplyConfiguration(new AgentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new FavouriteConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new FavouriteDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new GuideConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new GuideDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new GuideDetailAttachmentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new BuyerGroupConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new BuyerGroupMemberConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertiesConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyFeatureConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyLocationConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyAddressConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new TourRequestConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferContingencyConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferPreparationStatusConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new EmailHistoryConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new SmsValidationConfiguration(providerName));

            #region SeedData
            modelBuilder.Entity<DefinitionLog>().HasData(SeedData.DefinitionSeed.Data());
            modelBuilder.Entity<DefinitionDetailLog>().HasData(SeedData.DefinitionDetailSeed.Data());
            #endregion

            base.OnModelCreating(modelBuilder);
        }
    }
}
