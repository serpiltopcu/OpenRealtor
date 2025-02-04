using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
