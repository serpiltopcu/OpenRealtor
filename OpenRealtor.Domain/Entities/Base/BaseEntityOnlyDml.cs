using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Base
{
    public abstract class BaseEntityOnlyDml
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long DmlUserId { get; set; }
        public DateTime DmlDate { get; set; } = DateTime.Now;
        public string DmlType { get; set; }
    }
}
