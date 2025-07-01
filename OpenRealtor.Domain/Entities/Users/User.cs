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
        public string Address { get; set; }
        public string StatusKey { get; set; }

        public virtual OfferPreparationStatus OfferPreparationStatus { get; set; }
        public ICollection<Favourite> Favourites { get; set; }
        public ICollection<UserDocument> Documents { get; set; }

        public User()
        {
            Favourites = new HashSet<Favourite>();
            Documents = new HashSet<UserDocument>();
        }
    }
}
