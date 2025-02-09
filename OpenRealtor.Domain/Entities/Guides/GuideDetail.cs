using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Guides
{
    public class GuideDetail:BaseEntityOnlyDml
    {
        public long GuideId { get; set; }
        [ForeignKey("GuideId")]
        public Guide Guide { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public short Order { get; set; }
        public string Icon { get; set; }
    }
}
