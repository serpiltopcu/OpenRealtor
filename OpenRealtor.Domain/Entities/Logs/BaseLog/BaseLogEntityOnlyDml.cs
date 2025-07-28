using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenRealtor.Domain.Entities.Logs.BaseLog
{
    public abstract class BaseLogEntityOnlyDml
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public bool IsActive { get; set; }
        public long DmlUserId { get; set; }
        public DateTime DmlDate { get; set; }
        public string DmlType { get; set; }
        public DateTime LogDate { get; set; }
    }
}
