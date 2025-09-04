using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Configurations.Definitions;
using OpenRealtor.Domain.Configurations.General;
using OpenRealtor.Domain.Configurations.HomeSearchPreferences;
using OpenRealtor.Domain.Configurations.Log.DefinitionLogs;
using OpenRealtor.Domain.Configurations.Logs.HomeSearchPreferenceLogs;
using OpenRealtor.Domain.Configurations.Logs.OfferLogs;
using OpenRealtor.Domain.Configurations.Logs.UserLogs;
using OpenRealtor.Domain.Configurations.Messages;
using OpenRealtor.Domain.Configurations.Offers;
using OpenRealtor.Domain.Configurations.Users;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Entities.HomeSearchPreferences;
using OpenRealtor.Domain.Entities.Logs.DefinitionLogs;
using OpenRealtor.Domain.Entities.Logs.HomeSearchPreferenceLogs;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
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

        public DbSet<User> Users { get; set; }

        // public DbSet<Favourite> Favourites { get; set; }
        // public DbSet<FavouriteDetail> FavouriteDetails { get; set; }
        // public DbSet<Guide> Guides { get; set; }
        // public DbSet<GuideDetail> GuideDetails { get; set; }
        //  public DbSet<GuideDetailAttachment> GuideDetailAttachments { get; set; }
        public DbSet<Definition> Definitions { get; set; }
        public DbSet<DefinitionDetail> DefinitionDetails { get; set; }
        //public DbSet<Properties> Properties { get; set; }
        //public DbSet<PropertyDetail> PropertyDetails { get; set; }
        //public DbSet<PropertyFeature> PropertyFeatures { get; set; }
        //public DbSet<PropertyLocation> PropertyLocations { get; set; }
        //public DbSet<PropertyAddress> PropertyAddresses { get; set; }
        //public DbSet<PropertyAttachment> PropertyAttachments { get; set; }
        //public DbSet<TourRequest> TourRequests { get; set; }
        public DbSet<ReferralSource> ReferralSources { get; set; }
        public DbSet<HomeSearchPreference> HomeSearchPreferences { get; set; }

        #region Offer
        public DbSet<Offer> Offers { get; set; }
        public DbSet<OfferContingency> OfferContingencies { get; set; }
        public DbSet<OfferDocument> OfferDocuments { get; set; }
        public DbSet<CoBuyer> CoBuyers { get; set; }
        public DbSet<Buyer> Buyers { get; set; }
        public DbSet<EscalationClause> EscalationClauses { get; set; }
        public DbSet<ContactRequest> ContactRequests { get; set; }
        #endregion

        public DbSet<OfferPreparationStatus> OfferPreparationStatuses { get; set; }
        public DbSet<EmailHistory> EmailHistories { get; set; }
        public DbSet<EmailValidation> EmailValidations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageDetail> MessageDetails { get; set; }
        public DbSet<UserTokenLog> UserTokenLogs { get; set; }
        public DbSet<UserDocument> UserDocuments { get; set; }
        public DbSet<UserRating> UserRatings { get; set; }
        public DbSet<OfferContingencyDetail> OfferContingencyDetails { get; set; }

        #region Logs
        // public DbSet<AgentLog> AgentLogs { get; set; }
        public DbSet<UserLog> UserLogs { get; set; }
        public DbSet<OfferLog> OfferLogs { get; set; }
        //public DbSet<FavouriteLog> FavouriteLogs { get; set; }
        //public DbSet<FavouriteDetailLog> FavouriteDetailLogs { get; set; }
        //public DbSet<GuideLog> GuideLogs { get; set; }
        //public DbSet<GuideDetailLog> GuideDetailLogs { get; set; }
        //public DbSet<GuideDetailAttachmentLog> GuideDetailAttachmentLogs { get; set; }
        public DbSet<DefinitionLog> DefinitionLogs { get; set; }
        public DbSet<DefinitionDetailLog> DefinitionDetailLogs { get; set; }
        //public DbSet<PropertiesLog> PropertyLogs { get; set; }
        //public DbSet<PropertyDetailLog> PropertyDetailLogs { get; set; }
        //public DbSet<PropertyFeatureLog> PropertyFeatureLogs { get; set; }
        //public DbSet<PropertyLocationLog> PropertyLocationLogs { get; set; }
        //public DbSet<PropertyAddressLog> PropertyAddressLogs { get; set; }
        //public DbSet<TourRequestLog> TourRequestLogs { get; set; }
        public DbSet<OfferContingencyLog> OfferContingencyLogs { get; set; }
        public DbSet<BuyerLog> BuyerLogs { get; set; }
        public DbSet<HomeSearchPreferenceLog> HomeSearchPreferenceLogs { get; set; }
        public DbSet<UserDocumentLog> UserDocumentLogs { get; set; }
        public DbSet<EscalationClauseLog> EscalationClauseLogs { get; set; }
        public DbSet<CoBuyerLog> CoBuyerLogs { get; set; }
        public DbSet<OfferDocumentLog> OfferDocumentLogs { get; set; }
        public DbSet<OfferContingencyDetailLog> OfferContingencyDetailLogs { get; set; }
        #endregion

        public DbSet<ReferAFriend> ReferAFriends { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MessageDetail>()
              .HasOne(m => m.ToUser)
              .WithMany()
              .HasForeignKey(m => m.ToUserId)
              .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MessageDetail>()
             .HasOne(m => m.FromUser)
             .WithMany()
             .HasForeignKey(m => m.FromUserId)
             .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Domain.Entities.Users.User>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Offers.Offer>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Offers.Buyer>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Offers.CoBuyer>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Offers.OfferContingency>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Offers.EscalationClause>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Offers.OfferDocument>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.HomeSearchPreferences.HomeSearchPreference>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Domain.Entities.Users.UserDocument>().HasQueryFilter(a => a.IsActive);

            var providerName = Database.ProviderName;

            modelBuilder.ApplyConfiguration(new UserConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new FavouriteConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new FavouriteDetailConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new GuideConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new GuideDetailConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new GuideDetailAttachmentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionDetailConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertiesConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyDetailConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyFeatureConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyLocationConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyAddressConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new TourRequestConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyAttachmentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new CoBuyerConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferContingencyConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferDocumentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new EscalationClauseConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferPreparationStatusConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new EmailHistoryConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new MessageConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new MessageDetailConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserTokenLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new HomeSearchPreferenceConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new ContactRequestConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new BuyerConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new ReferralSourceConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferDocumentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserDocumentConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new EmailValidationConfirmation(providerName));
            modelBuilder.ApplyConfiguration(new UserRatingConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new ReferAFriendConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferContingencyDetailConfiguration(providerName));

            #region Logs 

            //modelBuilder.ApplyConfiguration(new AgentLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new FavouriteLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new FavouriteDetailLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new HomeSearchPreferenceLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new DefinitionDetailLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertiesLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyDetailLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyFeatureLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyLocationLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new PropertyAddressLogConfiguration(providerName));
            //modelBuilder.ApplyConfiguration(new TourRequestLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferContingencyLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferDocumentLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new EscalationClauseLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new BuyerLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new UserDocumentLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferDocumentLogConfiguration(providerName));
            modelBuilder.ApplyConfiguration(new OfferContingencyDetailLogConfiguration(providerName));
            #endregion

            #region SeedData
            modelBuilder.Entity<Definition>().HasData(SeedData.DefinitionSeed.Data());
            modelBuilder.Entity<DefinitionDetail>().HasData(SeedData.DefinitionDetailSeed.Data());
            #endregion

            base.OnModelCreating(modelBuilder);
        }
    }
}
