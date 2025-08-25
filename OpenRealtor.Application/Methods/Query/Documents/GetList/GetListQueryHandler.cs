using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.DefinitionModels;
using Shared.Dto.OfferModel;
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
            var list = context.UserDocuments.AsNoTracking()
                .Where(a => a.UserId == currentUserService.GetUserId() &&
                            (request.Type == "all"
                                ? (a.DocumentTypeKey == UserDocumentTypeKeyModel.InitialDeposit || a.DocumentTypeKey == UserDocumentTypeKeyModel.PreApproval || a.DocumentTypeKey == UserDocumentTypeKeyModel.Others)
                                : a.DocumentTypeKey == request.Type));

            var model = await list.Select(a => new GetListDto()
            {
                Id = EncryptDecryptHelper.Encrypt(a.Id),
                File = request.Type.IsNullOrEmpty() ? a.File : null,
                ContentType = a.ContentType,
                FileName = a.FileName,
                Type = a.DocumentTypeKey == UserDocumentTypeKeyModel.PreApproval ? "Pre-Approval" : "Initial-Deposit",
                Date = a.CreatedDate.ConvertToDateTimeFormat(),
            }).ToListAsync(cancellationToken);

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }
    }
}
