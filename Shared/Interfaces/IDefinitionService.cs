using Shared.Dto.DefinitionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Interfaces
{
    public interface IDefinitionService
    {
        Task<List<GetDefinitionKeyModel>> GetDefinitionDetails(Guid?[] definitionIds, CancellationToken cancellationToken);
        string GetDefinitionValue(List<GetDefinitionKeyModel> definitionKeyModels, Guid? definitionId, string key);
    }
}
