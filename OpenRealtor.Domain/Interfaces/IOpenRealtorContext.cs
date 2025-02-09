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

        
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        DatabaseFacade Database { get; }
        int SaveChanges();
    }
}
