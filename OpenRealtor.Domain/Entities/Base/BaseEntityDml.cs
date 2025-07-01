using OpenRealtor.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenRealtor.Domain.Entities.Base
{
    public abstract class BaseEntityDml
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long DmlUserId { get; set; }
        public DateTime DmlDate { get; set; } 
        public string DmlType { get; set; }
    }
}
