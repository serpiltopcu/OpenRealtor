using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Offers;

namespace OpenRealtor.Domain.Entities.Users
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string RoleTypeKey { get; set; }
        public string StatusKey { get; set; }

        public virtual  OfferPreparationStatus OfferPreparationStatus { get; set; }
        public virtual  ICollection<Favourite> Favourites { get; set; }
        public virtual ICollection<BuyerGroup> BuyerGroups { get; set; }
        public virtual ICollection<BuyerGroupMember> BuyerGroupMembers { get; set; }
        public virtual ICollection<Offer> Offers { get; set; }

        public User()
        {
            Favourites = new HashSet<Favourite>();
            BuyerGroups = new HashSet<BuyerGroup>();
            BuyerGroupMembers = new HashSet<BuyerGroupMember>();
            Offers = new HashSet<Offer>();
        }
    }
}
