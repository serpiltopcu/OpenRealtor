using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Property;


public class PropertyLocation : BaseEntityOnlyDml
{
    public long PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Properties Property { get; set; }
    public decimal Lat { get; set; }
    public decimal Lng { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
}
