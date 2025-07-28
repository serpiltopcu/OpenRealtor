using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Property
{
    public class PropertyFeature : BaseEntity
    {
        public long PropertyId { get; set; }
        [ForeignKey("PropertyId")]
        public Properties Property { get; set; }
        public string ParameterKey { get; set; }
        public string ParameterValue { get; set; }
    }
}
