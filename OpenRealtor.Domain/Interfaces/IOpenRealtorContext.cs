using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Entities.Form;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Entities.Logs.DefinitionLogs;
using OpenRealtor.Domain.Entities.Logs.FormLogs;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Interfaces
{
    public interface IOpenRealtorContext
    {
        DbSet<User> Users { get; set; }
        DbSet<Favourite> Favourites { get; set; }
        DbSet<FavouriteDetail> FavouriteDetails { get; set; }
        DbSet<Guide> Guides { get; set; }
        DbSet<GuideDetail> GuideDetails { get; set; }
        DbSet<GuideDetailAttachment> GuideDetailAttachments { get; set; }
        DbSet<Definition> Definitions { get; set; }
        DbSet<DefinitionDetail> DefinitionDetails { get; set; }
        DbSet<Properties> Properties { get; set; }
        DbSet<PropertyDetail> PropertyDetails { get; set; }
        DbSet<PropertyFeature> PropertyFeatures { get; set; }
        DbSet<PropertyAttachment> PropertyAttachments { get; set; }
        DbSet<PropertyLocation> PropertyLocations { get; set; }
        DbSet<PropertyAddress> PropertyAddresses { get; set; }
        DbSet<HomeSearchPreference> HomeSearchPreferences { get; set; }
        DbSet<TourRequest> TourRequests { get; set; }
        DbSet<ContactRequest> ContactRequests { get; set; }
        #region Offer
        DbSet<Offer> Offers { get; set; }
        DbSet<OfferContingency> OfferContingencies { get; set; }
        DbSet<OfferDocument> OfferDocuments { get; set; }
        DbSet<CoBuyer> CoBuyers { get; set; }
        DbSet<EscalationClause> EscalationClauses { get; set; }
        #endregion 

        DbSet<EmailHistory> EmailHistories { get; set; }
        DbSet<SmsValidation> SmsValidations { get; set; }
        DbSet<Message> Messages { get; set; }
        DbSet<MessageDetail> MessageDetails { get; set; }
        DbSet<UserTokenLog> UserTokenLogs { get; set; }

        #region Logs
        DbSet<AgentLog> AgentLogs { get; set; }
        DbSet<UserLog> UserLogs { get; set; }
        DbSet<OfferLog> OfferLogs { get; set; }
        DbSet<FavouriteLog> FavouriteLogs { get; set; }
        DbSet<FavouriteDetailLog> FavouriteDetailLogs { get; set; }
        DbSet<GuideLog> GuideLogs { get; set; }
        DbSet<GuideDetailLog> GuideDetailLogs { get; set; }
        DbSet<GuideDetailAttachmentLog> GuideDetailAttachmentLogs { get; set; }
        DbSet<DefinitionLog> DefinitionLogs { get; set; }
        DbSet<DefinitionDetailLog> DefinitionDetailLogs { get; set; }
        DbSet<PropertiesLog> PropertyLogs { get; set; }
        DbSet<PropertyDetailLog> PropertyDetailLogs { get; set; }
        DbSet<PropertyFeatureLog> PropertyFeatureLogs { get; set; }
        DbSet<PropertyLocationLog> PropertyLocationLogs { get; set; }
        DbSet<PropertyAddressLog> PropertyAddressLogs { get; set; }
        DbSet<TourRequestLog> TourRequestLogs { get; set; }
        DbSet<OfferContingencyLog> OfferContingencuLogs { get; set; }
        DbSet<OfferDetailLog> OfferDetailLogs { get; set; }
        DbSet<HomeSearchPreferenceLog> HomeSearchPreferenceLogs { get; set; }
        #endregion

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        DatabaseFacade Database { get; }
        int SaveChanges();
    }
}
