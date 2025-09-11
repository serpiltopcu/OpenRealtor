using System.ComponentModel.DataAnnotations.Schema;

namespace OpenRealtor.Domain.Entities.Definitions;

public class DefinitionDetail
{
    public long Id { get; set; }

    public long DefinitionId { get; set; }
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
