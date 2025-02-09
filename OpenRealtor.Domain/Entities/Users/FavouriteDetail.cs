using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Property;

namespace OpenRealtor.Domain.Entities.Users;

public class FavouriteDetail: BaseEntity
{
    public long FavouriteId { get; set; }
    [ForeignKey("FavouriteId")]
    public Favourite Favourite { get; set; }
    public long PropertyId{ get; set; }
    [ForeignKey("PropertyId")]
    public Properties Property { get; set; }
    public bool IsActive { get; set; }
}
