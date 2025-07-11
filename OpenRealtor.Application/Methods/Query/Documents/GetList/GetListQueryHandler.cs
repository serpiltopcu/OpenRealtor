using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.DefinitionModels;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.Documents.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {
        private List<GetDefinitionKeyModel> _definitionKeys;
        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {
            var list =  context.UserDocuments.AsNoTracking().Where(a => a.UserId == currentUserService.GetUserId());

            var model = await list.Select(a => new GetListDto()
            {
                Id = EncryptDecryptHelper.Encrypt(a.Id),
                File = a.File,
                ContentType = a.ContentType,
                FileName = a.FileName,
                Type = a.DocumentTypeKey == UserDocumentTypeKeyModel.PreApproval ? "Pre-Approval" : "Initial-Deposit",
                Date = a.CreatedDate.ConvertToSpecialFormat(),
            }).ToListAsync(cancellationToken);

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }
    }
}
