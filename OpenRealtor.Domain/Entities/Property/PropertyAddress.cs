using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Property
{
    public class PropertyAddress : BaseEntity
    {
        public long PropertyId { get; set; }
        [ForeignKey("PropertyId")]
        public Properties Property { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }

    }
}
