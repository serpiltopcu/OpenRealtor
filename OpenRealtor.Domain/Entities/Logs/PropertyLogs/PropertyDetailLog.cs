using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs
{
    public class PropertyDetailLog : BaseLogEntity
    {
        public long PropertyId { get; set; }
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
