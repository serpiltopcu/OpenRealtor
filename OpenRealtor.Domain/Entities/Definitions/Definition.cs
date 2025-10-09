namespace OpenRealtor.Domain.Entities.Definitions;

public class Definition
{
    public long Id { get; set; }
    public string Value { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime DmlDate { get; set; }
    public string DmlType { get; set; }
    public long DmlUserId { get; set; }
}
