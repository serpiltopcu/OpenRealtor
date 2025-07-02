using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.Drafts.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {
        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {
            var data = await context.Drafts.Where(a => a.UserId == currentUserService.GetUserId()).Select(a => new GetListDto
            {
                Date = a.DmlDate.ToString("MM/dd/yyyy"),
                Id = EncryptDecryptHelper.Encrypt(a.Id),
            }).ToListAsync(cancellationToken);

            return DefaultResponse<List<GetListDto>>.Successful(data);
        }
    }
}
