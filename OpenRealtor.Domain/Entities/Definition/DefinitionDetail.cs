using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Definition
{
    public class DefinitionDetail
    {
        public Guid Id { get; set; }

        public Guid DefinitionId { get; set; }
        [ForeignKey("DefinitionId")]
        public Definition Definition { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public short Order { get; set; }
        public bool IsActive { get; set; }
        public DateTime DmlDate { get; set; }
        public string DmlType { get; set; }
        public long DmlUserId { get; set; }
    }
}
