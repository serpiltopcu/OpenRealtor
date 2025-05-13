using OpenRealtor.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenRealtor.Domain.Entities.Base
{
    public abstract class BaseEntityOnlyDml
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public bool IsActive { get; set; }
        public long DmlUserId { get; set; }
        public DateTime DmlDate { get; set; } = DateTime.Now;
        public string DmlType { get; set; }
    }
}
