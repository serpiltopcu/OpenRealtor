using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto.DefinitionModels;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Services
{
    public class DefinitionService(IOpenRealtorContext context): IDefinitionService
    {
        public async Task<List<GetDefinitionKeyModel>> GetDefinitionDetails(Guid?[] definitionIds, CancellationToken cancellationToken)
        {
            var dto = await context.DefinitionDetails
                  .Include(y => y.Definition)
                  .AsNoTracking()
                  .Where(z => definitionIds.Any(v => v == z.DefinitionId))
                  .Select(a => new GetDefinitionKeyModel()
                  {
                      DefinitionId = a.DefinitionId,
                      Value = a.Value,
                      Key = a.Key
                  })
                  .ToListAsync(cancellationToken);

            return dto;
        }

        public string GetDefinitionValue(List<GetDefinitionKeyModel> definitionKeyModels, Guid? definitionId, string key) { return definitionKeyModels
                .Find(a=> (a.DefinitionId == definitionId || definitionId == null) && a.Key == key)?.Value; }  
    }
}
