using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Property;

public class TourRequest: BaseEntityOnlyDml
{
    public long PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Properties Property { get; set; }
    public long UserId { get; set; }
    [ForeignKey("UserId")]
    public User User { get; set; }
    public DateTime RequestDate { get; set; }
    public string StatusKey { get; set; }
    public string Note { get; set; }
}
