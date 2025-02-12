using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Users
{
    public class UserTokenLog : BaseEntity
    {
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public string DeviceId { get; set; }
        public string TokenCode { get; set; }
        public string Language { get; set; }
        public string ClientIp { get; set; }
        public bool IsActive { get; set; }
    }
}
