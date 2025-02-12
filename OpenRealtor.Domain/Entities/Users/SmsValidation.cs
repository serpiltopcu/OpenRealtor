using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Users
{
    public class SmsValidation : BaseEntityOnlyDml
    {
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public DateTime ExpireDate { get; set; }
        public bool IsUsed { get; set; }

    }
}
