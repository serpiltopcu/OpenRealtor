using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.DefinitionModels;
using Shared.Dto.OfferModel;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Interfaces;
using System.Drawing.Printing;

namespace OpenRealtor.Application.Methods.Query.Documents.GetAllList
{
    public class GetAllListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetAllListQuery, DefaultResponseWithTotalCount<List<GetAllListDto>>>
    {
        public async Task<DefaultResponseWithTotalCount<List<GetAllListDto>>> Handle(GetAllListQuery request, CancellationToken cancellationToken)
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

        private async Task<DefaultResponseWithTotalCount<List<GetAllListDto>>> GetAllList(
            GetAllListQuery request, CancellationToken cancellationToken)
        {
            var query = context.UserDocuments.AsNoTracking()
       .Where(a => a.UserId == currentUserService.GetUserId());

            if (string.Equals(request.Type, "all", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(a =>
                    a.DocumentTypeKey == UserDocumentTypeKeyModel.InitialDeposit ||
                    a.DocumentTypeKey == UserDocumentTypeKeyModel.PreApproval ||
                    a.DocumentTypeKey == UserDocumentTypeKeyModel.Others);
            }
            else
            {
                query = query.Where(a => a.DocumentTypeKey == request.Type);
                request.Skip = 0;
                request.Take = 5;
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var baseQuery = query
    .OrderByDescending(a => a.Id)
    .Select(a => new
    {
        a.Id,
        a.File,
        a.ContentType,
        a.FileName,
        a.DocumentTypeKey,
        a.CreatedDate
    });

            if (request.Take.HasValue && request.Take.Value > 0)
            {
                var pageIndex = Math.Max(0, request.Skip ?? 0);
                baseQuery = baseQuery
                    .Skip(pageIndex * request.Take.Value)
                    .Take(request.Take.Value);
            }

            var data = await baseQuery.ToListAsync(cancellationToken);

            var model = data.OrderByDescending(a=>a.Id).Select(a => new GetAllListDto
            {
                Id = EncryptDecryptHelper.Encrypt(a.Id),
                File = a.File,
                ContentType = a.ContentType,
                FileName = a.FileName,
                Type = MapDocumentType(a.DocumentTypeKey),
                Date = a.CreatedDate.ConvertToDateTimeFormat(),
            }).ToList();

            return DefaultResponseWithTotalCount<List<GetAllListDto>>.Successful(model, totalCount);
        }

    }
}
