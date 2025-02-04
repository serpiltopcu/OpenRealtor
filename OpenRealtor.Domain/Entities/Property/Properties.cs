using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Property
{
    public class Properties : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        /// <summary>
        /// DECIMAL(10,2)
        /// </summary>
        public decimal Price { get; set; }
        public string StatusKey { get; set; }
        public string TypeKey { get; set; }
        public string ListingStatusKey { get; set; }
        public string ListingTypeKey { get; set; }
        public long? AgentId { get; set; }
        [ForeignKey("AgentId")]
        public Agent Agent { get; set; }
    }
}
