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

namespace OpenRealtor.Application.Methods.Query.Documents.GetAllList
{
    public class GetAllListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetAllListQuery, DefaultResponse<List<GetAllListDto>>>
    {
        public async Task<DefaultResponse<List<GetAllListDto>>> Handle(GetAllListQuery request, CancellationToken cancellationToken)
        {
            return await GetAllList(request, cancellationToken);
        }


        private static string MapDocumentType(string key) => key switch
        {
            UserDocumentTypeKeyModel.PreApproval => "Pre-Approval",
            UserDocumentTypeKeyModel.InitialDeposit => "Initial-Deposit",
            UserDocumentTypeKeyModel.Others => "Others",
            _ => key
        };

        private async Task<DefaultResponse<List<GetAllListDto>>> GetAllList(
            GetAllListQuery request, CancellationToken cancellationToken)
        {
            var data = await context.UserDocuments.AsNoTracking()
                .Where(a => a.UserId == currentUserService.GetUserId() &&
                            (request.Type == "all"
                                ? (a.DocumentTypeKey == UserDocumentTypeKeyModel.InitialDeposit || a.DocumentTypeKey == UserDocumentTypeKeyModel.PreApproval || a.DocumentTypeKey == UserDocumentTypeKeyModel.Others)
                                : a.DocumentTypeKey == request.Type))
                .Select(a => new
                {
                    a.Id,
                    a.File,
                    a.ContentType,
                    a.FileName,
                    a.DocumentTypeKey,
                    a.CreatedDate
                })
                .ToListAsync(cancellationToken);

            var model = data.Select(a => new GetAllListDto
            {
                Id = EncryptDecryptHelper.Encrypt(a.Id),
                File = a.File,
                ContentType = a.ContentType,
                FileName = a.FileName,
                Type = MapDocumentType(a.DocumentTypeKey),
                Date = a.CreatedDate.ConvertToDateTimeFormat(),
            }).ToList();

            return DefaultResponse<List<GetAllListDto>>.Successful(model);
        }

    }
}
