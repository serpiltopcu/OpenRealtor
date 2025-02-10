using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Logs.BaseLog
{
    public abstract class BaseLogEntityOnlyDml
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long DmlUserId { get; set; }
        public DateTime DmlDate { get; set; } = DateTime.Now;
        public string DmlType { get; set; }
        public DateTime LogDate { get; set; } = DateTime.Now;
        public string LogType { get; set; }
    }
}
