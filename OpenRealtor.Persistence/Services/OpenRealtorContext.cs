using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Configurations.Definitions;
using OpenRealtor.Domain.Configurations.Guides;
using OpenRealtor.Domain.Configurations.Log.DefinitionLogs;
using OpenRealtor.Domain.Configurations.Log.GuideLogs;
using OpenRealtor.Domain.Configurations.Log.OfferLogs;
using OpenRealtor.Domain.Configurations.Logs.PropertyLogs;
using OpenRealtor.Domain.Configurations.Logs.UserLogs;
using OpenRealtor.Domain.Configurations.Messages;
using OpenRealtor.Domain.Configurations.Offers;
using OpenRealtor.Domain.Configurations.Property;
using OpenRealtor.Domain.Configurations.Users;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Entities.Logs.DefinitionLogs;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Logs.UserLogs;

namespace OpenRealtor.Persistence.Services
{
    public class OpenRealtorContext : DbContext, IOpenRealtorContext
    {
        public OpenRealtorContext(DbContextOptions<OpenRealtorContext> options)
            : base(options)
        {
        }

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
        public DbSet<Properties> Properties { get; set; }
        public DbSet<PropertyDetail> PropertyDetails { get; set; }
        public DbSet<PropertyFeature> PropertyFeatures { get; set; }
        public DbSet<PropertyLocation> PropertyLocations { get; set; }
        public DbSet<PropertyAddress> PropertyAddresses { get; set; }
        public DbSet<PropertyAttachment> PropertyAttachments { get; set; }
        public DbSet<TourRequest> TourRequests { get; set; }
        public DbSet<OfferContingency> OfferContingencies { get; set; }
        public DbSet<OfferDetail> OfferDetails { get; set; }
        public DbSet<OfferPreparationStatus> OfferPreparationStatuses { get; set; }
        public DbSet<EmailHistory> EmailHistories { get; set; }
        public DbSet<SmsValidation> SmsValidations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageDetail> MessageDetails { get; set; }
        public DbSet<UserTokenLog> UserTokenLogs { get; set; }

        #region Logs
        public DbSet<AgentLog> AgentLogs { get; set; }
        public DbSet<UserLog> UserLogs { get; set; }
        public DbSet<OfferLog> OfferLogs { get; set; }
        public DbSet<FavouriteLog> FavouriteLogs { get; set; }
        public DbSet<FavouriteDetailLog> FavouriteDetailLogs { get; set; }
        public DbSet<GuideLog> GuideLogs { get; set; }
        public DbSet<GuideDetailLog> GuideDetailLogs { get; set; }
        public DbSet<GuideDetailAttachmentLog> GuideDetailAttachmentLogs { get; set; }
        public DbSet<DefinitionLog> DefinitionLogs { get; set; }
        public DbSet<DefinitionDetailLog> DefinitionDetailLogs { get; set; }
        public DbSet<BuyerGroupLog> BuyerGroupLogs { get; set; }
        public DbSet<BuyerGroupMemberLog> BuyerGroupMemberLogs { get; set; }
        public DbSet<PropertiesLog> PropertyLogs { get; set; }
        public DbSet<PropertyDetailLog> PropertyDetailLogs { get; set; }
        public DbSet<PropertyFeatureLog> PropertyFeatureLogs { get; set; }
        public DbSet<PropertyLocationLog> PropertyLocationLogs { get; set; }
        public DbSet<PropertyAddressLog> PropertyAddressLogs { get; set; }
        public DbSet<TourRequestLog> TourRequestLogs { get; set; }
        public DbSet<OfferContingencyLog> OfferContingencuLogs { get; set; }
        public DbSet<OfferDetailLog> OfferDetailLogs { get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var providerName = Database.ProviderName;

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
            modelBuilder.ApplyConfiguration(new MessageConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new MessageDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserTokenLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyAttachmentConfiguration(providerName));

            #region Logs 

            modelBuilder.ApplyConfiguration(new AgentLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new FavouriteLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new FavouriteDetailLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new GuideLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new GuideDetailLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new GuideDetailAttachmentLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionDetailLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new BuyerGroupLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new BuyerGroupMemberLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertiesLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyDetailLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyFeatureLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyLocationLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new PropertyAddressLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new TourRequestLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferContingencyLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferDetailLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferPreparationStatusLogConfiguration(providerName));
            #endregion

            #region SeedData
            modelBuilder.Entity<DefinitionLog>().HasData(SeedData.DefinitionSeed.Data());
            modelBuilder.Entity<DefinitionDetailLog>().HasData(SeedData.DefinitionDetailSeed.Data());
            #endregion

            base.OnModelCreating(modelBuilder);
        }
    }
}
