using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;
using System.Globalization;

namespace OpenRealtor.Application.Methods.Command.Admin.Offer.UpdateOfferStatus
{
    public class UpdateOfferStatusCommandHAndler(
        IOpenRealtorContext context,
        ICurrentUserService currentUserService,
        IAdminService adminService,
        IOfferService offerService
    ) : IRequestHandler<UpdateOfferStatusCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();

        public async Task<DefaultResponse> Handle(UpdateOfferStatusCommand request, CancellationToken cancellationToken)
            => await UpdateOfferStatus(request, cancellationToken);

        private async Task<DefaultResponse> UpdateOfferStatus(UpdateOfferStatusCommand request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse.Failure("Admin:YouAreNotAdmin");

            var offer = await context.Offers
                .FindAsync(new object[] { request.Id }, cancellationToken);
            if (offer is null)
                return DefaultResponse.Failure("OfferIsNotFound");

            await using var tx = await context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                if (request.StatusKey == OfferStatusKeyModel.Accepted)
                {
                    await AddFullTaskAsync(offer, cancellationToken);

                    offer.AcceptedDate = DateTime.Now;
                }

                if (request.StatusKey != OfferStatusKeyModel.Accepted)
                {
                    var details = context.OfferContingencyDetails.Include(a => a.OfferContingency).Where(a => a.OfferContingency.OfferId == offer.Id);
                    await details.ForEachAsync(a =>
                     {
                         a.IsActive = false;
                         a.DmlDate = DateTime.Now;
                         a.DmlType = DmlTypeModel.Update;
                         a.DmlUserId = _userId;
                         a.OfferContingency.IsActive = false;
                         a.OfferContingency.DmlDate = DateTime.Now;
                         a.OfferContingency.DmlType = DmlTypeModel.Update;
                         a.OfferContingency.DmlUserId = _userId;
                     }, cancellationToken);
                }

                offer.StatusKey = request.StatusKey;
                offer.StatusReason = request.Reason;
                offer.DmlDate = DateTime.Now;
                offer.DmlType = DmlTypeModel.Update;
                offer.DmlUserId = _userId;

                await context.OfferLogs.AddAsync(Domain.Entities.Offers.Offer.AddLog(offer), cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                await tx.CommitAsync(cancellationToken);
                return DefaultResponse.Successful();
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }


        private async Task AddFullTaskAsync(Domain.Entities.Offers.Offer offer, CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            var otherData = await context.OfferContingencies
                .Include(c => c.OfferContingencyDetails.Where(d => d.IsActive))
                .FirstOrDefaultAsync(c =>
                    c.OfferId == offer.Id &&
                    c.TypeKey == ContingencyTypeKeyModel.OtherData &&
                    c.IsActive, cancellationToken);

            if (otherData is null)
            {
                otherData = new OfferContingency
                {
                    IsActive = true,
                    OfferId = offer.Id,
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    IsSelect = true,
                    TypeKey = ContingencyTypeKeyModel.OtherData
                };
                await context.OfferContingencies.AddAsync(otherData, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }
            else
            {
                otherData.IsSelect = true;
                otherData.DmlUserId = _userId;
                otherData.DmlDate = now;
            }

            static string Iso(DateTime dt) => dt.ToString("o", CultureInfo.InvariantCulture);

            async Task<OfferContingencyDetail> UpsertDetailAsync(OfferContingency oc, string key, string value, int order, DateTime? actionDate)
            {
                OfferContingencyDetail existing = null;

                if (oc.Id != 0)
                {
                    existing = await context.OfferContingencyDetails
                        .Where(d => d.OfferContingencyId == oc.Id && d.ParameterTypeKey == key && d.IsActive)
                        .OrderByDescending(d => d.CreatedDate)
                        .FirstOrDefaultAsync(cancellationToken);
                }

                if (existing == null)
                {
                    var d = new OfferContingencyDetail
                    {
                        OfferContingency = oc,
                        IsActive = true,
                        ParameterTypeKey = key,
                        ParameterValue = value,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        StatusKey = OfferTaskStatusKeyModel.NotStarted,
                        DmlType = DmlTypeModel.Insert,
                        Order = order,
                        ActionDate = actionDate
                    };
                    await context.OfferContingencyDetails.AddAsync(d, cancellationToken);
                    return d;
                }

                if (string.Equals(existing.ParameterValue, value, StringComparison.Ordinal))
                    return existing;

                existing.ParameterValue = value;
                existing.DmlUserId = _userId;
                existing.DmlDate = now;
                existing.DmlType = DmlTypeModel.Update;
                return existing;
            }

            var touchedDetails = new List<OfferContingencyDetail>();
            var acceptedDate = now;

            var datePlus1 = offerService.ShiftBusinessDays(acceptedDate, 1);
            touchedDetails.Add(await UpsertDetailAsync(otherData,
                ContingencyOtherDataTypeKeyModel.InitialDeposit,
                Iso(datePlus1), 1, datePlus1));

            touchedDetails.Add(await UpsertDetailAsync(otherData,
                ContingencyOtherDataTypeKeyModel.OfferValidityDate,
                Iso(offerService.ShiftBusinessDays(acceptedDate, 2)), 2, datePlus1));

            if (offer.PSSignDate.HasValue)
            {
                var dateMinus3 = offerService.ShiftBusinessDays(acceptedDate, -3);
                var dateMinus1 = offerService.ShiftBusinessDays(acceptedDate, -1);
                touchedDetails.Add(await UpsertDetailAsync(otherData,
                    ContingencyOtherDataTypeKeyModel.PS,
                    Iso(offer.PSSignDate.Value.ToDateTimeOffset()), 9, dateMinus3));

                touchedDetails.Add(await UpsertDetailAsync(otherData,
                    ContingencyOtherDataTypeKeyModel.AdditionalDeposit,
                    Iso(offer.PSSignDate.Value.ToDateTimeOffset()), 10, dateMinus1));
            }

            if (offer.ClosingDate.HasValue)
            {
                var dateMinus14 = offerService.ShiftBusinessDays(offer.ClosingDate.Value, -14).ToDateTimeOffset();
                var dateMinus3 = offerService.ShiftBusinessDays(offer.ClosingDate.Value, -3).ToDateTimeOffset();

                touchedDetails.Add(await UpsertDetailAsync(otherData,
                    ContingencyOtherDataTypeKeyModel.SecureHomeownersInsurance,
                    Iso(offer.ClosingDate.Value.ToDateTimeOffset().AddDays(-7)), 13, dateMinus14));

                touchedDetails.Add(await UpsertDetailAsync(otherData,
                   ContingencyOtherDataTypeKeyModel.FinalWalkthrough,
                   Iso(offer.ClosingDate.Value.AddDays(-1).ToDateTimeOffset()), 14, dateMinus3));

                touchedDetails.Add(await UpsertDetailAsync(otherData,
                   ContingencyOtherDataTypeKeyModel.ClosingDate,
                   Iso(offer.ClosingDate.Value.ToDateTimeOffset()), 15, dateMinus3));
            }

            await context.SaveChangesAsync(cancellationToken);

            await context.OfferContingencyLogs.AddAsync(OfferContingency.AddLog(otherData), cancellationToken);

            var changed = touchedDetails
                .Where(d => d.DmlType == DmlTypeModel.Insert || d.DmlType == DmlTypeModel.Update)
                .ToList();

            await context.OfferContingencyDetailLogs.AddRangeAsync(
                OfferContingencyDetail.AddLog(changed), cancellationToken);

            await UpdateContingencies(offer.Id, acceptedDate, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

        }

        private async Task UpdateContingencies(long offerId, DateTime actionDate, CancellationToken cancellationToken)
        {
            var data = await context.OfferContingencyDetails.Include(a => a.OfferContingency)
                 .Where(a => a.OfferContingency.OfferId == offerId &&
                 (a.OfferContingency.TypeKey == ContingencyTypeKeyModel.Inspection || a.OfferContingency.TypeKey == ContingencyTypeKeyModel.PEST || a.OfferContingency.TypeKey == ContingencyTypeKeyModel.Radon)
                 && a.IsActive && a.OfferContingency.IsActive
                 && !a.ActionDate.HasValue
                 && a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.FromDate).ToListAsync(cancellationToken);

            if (data != null)
            {
                data.ForEach(a =>
                {
                    a.ActionDate = actionDate;
                    a.DmlDate = DateTime.Now;
                    a.DmlType = DmlTypeModel.Update;
                    a.DmlUserId = _userId;
                });
            }
        }
    }
}
