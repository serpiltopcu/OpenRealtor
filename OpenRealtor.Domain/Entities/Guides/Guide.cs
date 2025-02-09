using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Guides;

public class Guide : BaseEntityOnlyDml
{
    public string Title { get; set; }
    public string Description { get; set; }
    public short Order { get; set; }

}
