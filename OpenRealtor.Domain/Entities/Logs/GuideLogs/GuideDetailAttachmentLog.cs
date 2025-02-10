using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.GuideLogs
{
    public class GuideDetailAttachmentLog : BaseLogEntityOnlyDmlLog
    {
        public long GuideDetailId { get; set; }
        [ForeignKey("GuideDetailId")]
        public GuideDetailLog GuideDetail { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string FileType { get; set; }
        public string FileSize { get; set; }
        public short Order { get; set; }
    }
}
