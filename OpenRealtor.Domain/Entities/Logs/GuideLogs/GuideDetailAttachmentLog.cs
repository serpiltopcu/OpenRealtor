using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.GuideLogs
{
    public class GuideDetailAttachmentLog : BaseLogEntityOnlyDml
    {
        public long GuideDetailId { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string FileType { get; set; }
        public string FileSize { get; set; }
        public short Order { get; set; }
    }
}
