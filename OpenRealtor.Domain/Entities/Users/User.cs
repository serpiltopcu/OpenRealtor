using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Entities.Offers;
using System.Net.Mail;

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
        public string ProviderTypeKey { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }

        public virtual OfferPreparationStatus OfferPreparationStatus { get; set; }
        public ICollection<Favourite> Favourites { get; set; }
        public ICollection<UserDocument> Documents { get; set; }
        public EmailValidation EmailValidation { get; set; }

        public User()
        {
            Favourites = new HashSet<Favourite>();
            Documents = new HashSet<UserDocument>();
        }

        public static UserLog AddLog(User arg) => new ()
        {
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            IsActive = arg.IsActive,
            Address = arg.Address,
            Email = arg.Email,
            IsEmailVerified = arg.IsEmailVerified,
            IsPhoneVerified = arg.IsPhoneVerified,
            LastName = arg.LastName,
            Name = arg.Name,
            PhoneNumber = arg.PhoneNumber,
            Provider = arg.ProviderTypeKey,
            RoleTypeKey = arg.RoleTypeKey,
            StatusKey = arg.StatusKey,
            Password = arg.Password,
            LogDate = DateTime.UtcNow,
            UserId = arg.Id
        };
    }
}
