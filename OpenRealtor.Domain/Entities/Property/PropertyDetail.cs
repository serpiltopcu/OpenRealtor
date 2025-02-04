using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Property
{
    public class PropertyDetail : BaseEntity
    {
        public long PropertyId { get; set; }
        [ForeignKey("PropertyId")]
        public Properties Property { get; set; }
        public short TotalBedrooms { get; set; }
        public short TotalFullBathrooms { get; set; }
        public short TotalHalfBathrooms { get; set; }
        /// <summary>
        /// DECIMAL(10,2)
        /// </summary>
        public decimal LotSize { get; set; }
        public decimal SquareSize { get; set; }

    }
}
