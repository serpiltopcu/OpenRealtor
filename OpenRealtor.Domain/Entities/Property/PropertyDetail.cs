using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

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
        public decimal LotSize { get; set; }
        public decimal SquareSize { get; set; }

    }
}
