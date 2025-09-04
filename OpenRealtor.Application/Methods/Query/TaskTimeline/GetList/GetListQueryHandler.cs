using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.TaskTimeline.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {
        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {

            var userData = await context.Users.FirstOrDefaultAsync(a => a.Id == currentUserService.GetUserId(), cancellationToken);

            var dto = await context.OfferContingencies
                .Include(a => a.OfferContingencyDetails)
                .Include(a => a.Offer)
                .AsNoTracking()
                .Where(a => (a.IsSelect && a.Offer.CreatedByUserId == currentUserService.GetUserId() || (a.Offer.CoBuyer != null && a.Offer.CoBuyer.Email == userData.Email)) && (a.Offer.StatusKey == OfferStatusKeyModel.Accepted || a.Offer.StatusKey == OfferStatusKeyModel.Submitted))
                .ToListAsync(cancellationToken);

            var groupList = dto.GroupBy(
                 a => a.OfferId,
                 a => a,
                 (key, list) => new
                 {
                     OfferId = key,
                     Contingencies = list
                .OrderByDescending(a => a.Id)
                .Select(c => new
                {
                    c.Id,
                    c.TypeKey,
                    c.OfferId,
                    c.Offer,
                    c.OfferContingencyDetails
                })
                .ToList()
                 }).ToList();

            var model = groupList.Select(a => new GetListDto()
            {
                Address = a.Contingencies.First().Offer.PropertyAddress,
                OfferId = EncryptDecryptHelper.Encrypt(a.OfferId),
                List = a.Contingencies
        .SelectMany(c =>
        {
            if (c.TypeKey == ContingencyTypeKeyModel.OtherData)
            {
                return c.OfferContingencyDetails.Select(a => new GetListInfoDto
                {
                    Id = EncryptDecryptHelper.Encrypt(a.Id),
                    TypeKey = a.ParameterTypeKey,
                    StatusKey = a.StatusKey,
                    Status = OfferTaskStatusKeyModel.GetStatusName(a.StatusKey),
                    DueDate = a.ParameterValue.ConvertStringToDatetime().Value,
                    OfDays = GetOfDays(a.ParameterValue.ConvertStringToDatetime().Value),
                    Order = a.Order
                });
            }
            else
            {


                var fromDetail = c.OfferContingencyDetails?
                    .Where(d => d.IsActive && d.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.FromDate)
                    .OrderByDescending(d => d.CreatedDate)
                    .FirstOrDefault();

                var toDetail = c.OfferContingencyDetails?
                    .Where(d => d.IsActive && d.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    .OrderByDescending(d => d.CreatedDate)
                    .FirstOrDefault();

                var items = new List<GetListInfoDto>();

                if (fromDetail != null)
                {
                    var due = fromDetail.ParameterValue.ConvertStringToDatetime().Value;
                    items.Add(new GetListInfoDto
                    {
                        Id = EncryptDecryptHelper.Encrypt(fromDetail.Id),
                        DueDate = due,
                        TypeKey = $"{c.TypeKey}FromDate",
                        StatusKey = fromDetail.StatusKey,
                        Status = OfferTaskStatusKeyModel.GetStatusName(fromDetail.StatusKey),
                        OfDays = GetOfDays(due),
                        Order = fromDetail.Order
                    });
                }

                if (toDetail != null)
                {
                    var due = toDetail.ParameterValue.ConvertStringToDatetime().Value;
                    items.Add(new GetListInfoDto
                    {
                        Id = EncryptDecryptHelper.Encrypt(toDetail.Id),
                        DueDate = due,
                        TypeKey = $"{c.TypeKey}ToDate",
                        StatusKey = toDetail.StatusKey,
                        Status = OfferTaskStatusKeyModel.GetStatusName(toDetail.StatusKey),
                        OfDays = GetOfDays(due),
                        Order = toDetail.Order
                    });
                }

                return items;
            }
        }).OrderBy(a => a.Order)
        .ToList()
            }).ToList();

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }

        private string GetOfDays(DateTime dueDate)
        {
            if (dueDate.Date < DateTime.Now.Date)
                return "Past";
            else if (dueDate.Date == DateTime.Now.Date)
                return "Last day";
            else
            {
                var days = (dueDate.Date - DateTime.Now.Date).Days;
                if (days == 1) return $"{days} day left";
                else return $"{days} days left";
            }
        }
    }
}
