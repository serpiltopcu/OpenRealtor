using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Guides;

public class Guide : BaseEntityOnlyDml
{
    public string Title { get; set; }
    public string Description { get; set; }
    public short Order { get; set; }

}
