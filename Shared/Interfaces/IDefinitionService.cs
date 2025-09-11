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
        Task<List<GetDefinitionKeyModel>> GetDefinitionDetails(long[] definitionIds, CancellationToken cancellationToken);
        string GetDefinitionValue(List<GetDefinitionKeyModel> definitionKeyModels, long? definitionId, string key);
    }
}
