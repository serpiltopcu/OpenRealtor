using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace OpenRealtor.Domain.Interfaces
{
    public interface IOpenRealtorContext
    {
        DbSet<Agent> Agents { get; set; }
        DbSet<User> Users { get; set; }
        DbSet<Offer> Offers { get; set; }
        DbSet<Favourite> Favourites { get; set; }
        DbSet<FavouriteDetail> FavouriteDetails { get; set; }
        DbSet<Guide> Guides { get; set; }
        DbSet<GuideDetail> GuideDetails { get; set; }
        DbSet<GuideDetailAttachment> GuideDetailAttachments { get; set; }
        DbSet<DefinitionLog> Definitions { get; set; }
        DbSet<DefinitionDetailLog> DefinitionDetails { get; set; }
        DbSet<BuyerGroup> BuyerGroups { get; set; }
        DbSet<BuyerGroupMember> BuyerGroupMembers { get; set; }
        DbSet<Properties> Properties { get; set; }
        DbSet<PropertyDetail> PropertyDetails { get; set; }
        DbSet<PropertyFeature> PropertyFeatures { get; set; }
        DbSet<PropertyLocation> PropertyLocations { get; set; }
        DbSet<PropertyAddress> PropertyAddresses { get; set; }
        DbSet<TourRequest> TourRequests { get; set; }
        DbSet<OfferContingency> OfferContingencies { get; set; }
        DbSet<OfferDetail> OfferDetails { get; set; }
        DbSet<EmailHistory> EmailHistories { get; set; }
        DbSet<SmsValidation> SmsValidations { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        DatabaseFacade Database { get; }
        int SaveChanges();
    }
}
