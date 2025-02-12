using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Property
{
    public class Properties : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string StatusKey { get; set; }
        public string TypeKey { get; set; }
        public string ListingStatusKey { get; set; }
        public string ListingTypeKey { get; set; }
        public long? AgentId { get; set; }
        [ForeignKey("AgentId")]
        public User Agent { get; set; }
        public string MlsId { get; set; }
    }
}
