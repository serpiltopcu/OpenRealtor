using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Helper;
using Shared.Interfaces;
using System.Net.Security;

namespace OpenRealtor.Application.Methods.Query.Drafts.Get
{
    public class GetQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetQuery, DefaultResponse<GetDto>>
    {
        public async Task<DefaultResponse<GetDto>> Handle(GetQuery request, CancellationToken cancellationToken)
        {
            return await Get(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetDto>> Get(GetQuery request, CancellationToken cancellationToken)
        {
            var data = await context.Drafts.FirstOrDefaultAsync(a => a.Id == EncryptDecryptHelper.Decrypt(request.DraftId), cancellationToken);

            return DefaultResponse<GetDto>.Successful(new GetDto()
            {
                JsonData = data?.JsonData,
                CurrentStep = data?.CurrentStep
            });
        }
    }
}
